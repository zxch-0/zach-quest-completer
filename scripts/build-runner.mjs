import { execFileSync } from 'node:child_process'
import { copyFileSync, existsSync, mkdirSync, statSync } from 'node:fs'
import { dirname, join, resolve } from 'node:path'
import { fileURLToPath } from 'node:url'

const root = resolve(dirname(fileURLToPath(import.meta.url)), '..')
const resources = join(root, 'src-tauri', 'resources')
const isWindows = process.platform === 'win32'

mkdirSync(resources, { recursive: true })

if (isWindows) {
  const target = join(resources, 'runner-win.exe')
  console.log('Building the Windows runner...')
  execFileSync('cargo', ['build', '--release', '--manifest-path', join(root, 'src-win', 'Cargo.toml')], {
    stdio: 'inherit',
    cwd: root
  })
  const built = join(root, 'src-win', 'target', 'release', 'runner-win.exe')
  if (!existsSync(built)) {
    throw new Error(`Binary not found: ${built}`)
  }
  copyFileSync(built, target)
  console.log(`Runner copied to ${target} (${Math.round(statSync(target).size / 1024)} KB)`)
} else {
  const target = join(resources, 'runner-win.exe')
  console.log('Non-Windows host: attempting an optional cross-build of the Windows runner.')

  let crossCompiled = false
  try {
    execFileSync('cargo', ['build', '--release', '--target', 'x86_64-pc-windows-gnu', '--manifest-path', join(root, 'src-win', 'Cargo.toml')], {
      stdio: 'inherit',
      cwd: root
    })
    const built = join(root, 'src-win', 'target', 'x86_64-pc-windows-gnu', 'release', 'runner-win.exe')
    if (existsSync(built)) {
      copyFileSync(built, target)
      crossCompiled = true
    }
  } catch {
    console.warn('Cross-build unavailable (missing mingw toolchain).')
  }

  if (!crossCompiled) {
    const sleepCandidates = ['/bin/sleep', '/usr/bin/sleep']
    const source = sleepCandidates.find((candidate) => existsSync(candidate))
    if (!source) {
      throw new Error('No fallback runner binary found.')
    }
    copyFileSync(source, target)
    console.log(`Fallback runner copied from ${source}.`)
  }
}
