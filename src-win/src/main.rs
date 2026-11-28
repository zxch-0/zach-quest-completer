#![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]
#![allow(clippy::upper_case_acronyms)]

use std::ffi::{c_void, OsStr};
use std::os::windows::ffi::OsStrExt;
use std::path::PathBuf;

type Handle = isize;
type WndProc = unsafe extern "system" fn(Handle, u32, usize, isize) -> isize;

#[repr(C)]
struct WndClassW {
    style: u32,
    lpfn_wnd_proc: Option<WndProc>,
    cb_cls_extra: i32,
    cb_wnd_extra: i32,
    h_instance: Handle,
    h_icon: Handle,
    h_cursor: Handle,
    hbr_background: Handle,
    lpsz_menu_name: *const u16,
    lpsz_class_name: *const u16,
}

#[repr(C)]
struct Msg {
    hwnd: Handle,
    message: u32,
    w_param: usize,
    l_param: isize,
    time: u32,
    pt_x: i32,
    pt_y: i32,
    private: u32,
}

#[repr(C)]
struct Rect {
    left: i32,
    top: i32,
    right: i32,
    bottom: i32,
}

#[repr(C)]
struct PaintStruct {
    hdc: Handle,
    erase: i32,
    paint: Rect,
    restore: i32,
    inc_update: i32,
    reserved: [u8; 32],
}

#[link(name = "user32")]
extern "system" {
    fn RegisterClassW(class: *const WndClassW) -> u16;
    fn CreateWindowExW(
        ex_style: u32,
        class_name: *const u16,
        window_name: *const u16,
        style: u32,
        x: i32,
        y: i32,
        width: i32,
        height: i32,
        parent: Handle,
        menu: Handle,
        instance: Handle,
        param: *mut c_void,
    ) -> Handle;
    fn ShowWindow(hwnd: Handle, command: i32) -> i32;
    fn UpdateWindow(hwnd: Handle) -> i32;
    fn DestroyWindow(hwnd: Handle) -> i32;
    fn DefWindowProcW(hwnd: Handle, msg: u32, w_param: usize, l_param: isize) -> isize;
    fn PostQuitMessage(code: i32);
    fn GetMessageW(msg: *mut Msg, hwnd: Handle, min: u32, max: u32) -> i32;
    fn TranslateMessage(msg: *const Msg) -> i32;
    fn DispatchMessageW(msg: *const Msg) -> isize;
    fn SetTimer(hwnd: Handle, id: usize, interval: u32, callback: isize) -> usize;
    fn BeginPaint(hwnd: Handle, paint: *mut PaintStruct) -> Handle;
    fn EndPaint(hwnd: Handle, paint: *const PaintStruct) -> i32;
    fn FillRect(hdc: Handle, rect: *const Rect, brush: Handle) -> i32;
    fn DrawTextW(hdc: Handle, text: *const u16, length: i32, rect: *mut Rect, flags: u32) -> i32;
    fn SetBkMode(hdc: Handle, mode: i32) -> i32;
    fn SetTextColor(hdc: Handle, color: u32) -> u32;
}

#[link(name = "gdi32")]
extern "system" {
    fn CreateSolidBrush(color: u32) -> Handle;
}

#[link(name = "kernel32")]
extern "system" {
    fn GetModuleHandleW(name: *const u16) -> Handle;
}

const WS_OVERLAPPED_CUSTOM: u32 = 0x00CA_0000;
const WS_EX_APPWINDOW: u32 = 0x0004_0000;
const SW_SHOW: i32 = 5;
const WM_CREATE: u32 = 0x0001;
const WM_DESTROY: u32 = 0x0002;
const WM_PAINT: u32 = 0x000F;
const WM_TIMER: u32 = 0x0113;
const DT_CENTER: u32 = 0x0000_0001;
const DT_VCENTER: u32 = 0x0000_0004;
const DT_SINGLELINE: u32 = 0x0000_0020;
const DT_WORDBREAK: u32 = 0x0000_0010;
const TRANSPARENT: i32 = 1;

fn wide(value: &str) -> Vec<u16> {
    OsStr::new(value).encode_wide().chain(std::iter::once(0)).collect()
}

fn executable_stem() -> String {
    std::env::current_exe()
        .ok()
        .and_then(|path| path.file_stem().map(|stem| stem.to_string_lossy().to_string()))
        .filter(|stem| !stem.is_empty())
        .unwrap_or_else(|| "Discord Game".to_string())
}

fn stop_marker() -> PathBuf {
    std::env::current_exe()
        .ok()
        .and_then(|path| path.parent().map(|parent| parent.join(".nebula-stop")))
        .unwrap_or_else(|| PathBuf::from(".nebula-stop"))
}

unsafe extern "system" fn wnd_proc(hwnd: Handle, msg: u32, w_param: usize, l_param: isize) -> isize {
    match msg {
        WM_CREATE => {
            SetTimer(hwnd, 1, 400, 0);
            0
        }
        WM_TIMER => {
            if stop_marker().exists() {
                DestroyWindow(hwnd);
            }
            0
        }
        WM_PAINT => {
            paint(hwnd);
            0
        }
        WM_DESTROY => {
            PostQuitMessage(0);
            0
        }
        _ => DefWindowProcW(hwnd, msg, w_param, l_param),
    }
}

unsafe fn paint(hwnd: Handle) {
    let mut paint_struct: PaintStruct = std::mem::zeroed();
    let hdc = BeginPaint(hwnd, &mut paint_struct);
    let mut client = Rect { left: 0, top: 0, right: 420, bottom: 150 };
    let brush = CreateSolidBrush(0x0012_0f0d);
    FillRect(hdc, &client, brush);

    SetBkMode(hdc, TRANSPARENT);
    SetTextColor(hdc, 0x00f5_f2f0);

    let title = wide(&executable_stem());
    let mut title_rect = Rect { left: 18, top: 44, right: 402, bottom: 84 };
    DrawTextW(hdc, title.as_ptr(), -1, &mut title_rect, DT_CENTER | DT_VCENTER | DT_SINGLELINE | DT_WORDBREAK);

    SetTextColor(hdc, 0x00b8_9cff);
    let subtitle = wide("Zach Free Orbs - quest in progress");
    let mut sub_rect = Rect { left: 18, top: 88, right: 402, bottom: 112 };
    DrawTextW(hdc, subtitle.as_ptr(), -1, &mut sub_rect, DT_CENTER | DT_SINGLELINE);

    EndPaint(hwnd, &paint_struct);
}

fn main() {
    unsafe {
        let instance = GetModuleHandleW(std::ptr::null());
        let class_name = wide("ZachFreeOrbsRunner");
        let title = wide(&executable_stem());

        let class = WndClassW {
            style: 0,
            lpfn_wnd_proc: Some(wnd_proc),
            cb_cls_extra: 0,
            cb_wnd_extra: 0,
            h_instance: instance,
            h_icon: 0,
            h_cursor: 0,
            hbr_background: 0,
            lpsz_menu_name: std::ptr::null(),
            lpsz_class_name: class_name.as_ptr(),
        };

        RegisterClassW(&class);

        let hwnd = CreateWindowExW(
            WS_EX_APPWINDOW,
            class_name.as_ptr(),
            title.as_ptr(),
            WS_OVERLAPPED_CUSTOM,
            120,
            120,
            440,
            168,
            0,
            0,
            instance,
            std::ptr::null_mut(),
        );

        if hwnd == 0 {
            return;
        }

        ShowWindow(hwnd, SW_SHOW);
        UpdateWindow(hwnd);

        let mut msg: Msg = std::mem::zeroed();
        while GetMessageW(&mut msg, 0, 0, 0) > 0 {
            TranslateMessage(&msg);
            DispatchMessageW(&msg);
        }
    }
}
