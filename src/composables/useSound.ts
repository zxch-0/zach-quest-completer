let context: AudioContext | null = null

function ctx(): AudioContext | null {
  if (typeof window === 'undefined') return null
  if (!context) {
    const Ctor = window.AudioContext ?? (window as unknown as { webkitAudioContext?: typeof AudioContext }).webkitAudioContext
    if (!Ctor) return null
    context = new Ctor()
  }
  return context
}

export function playChime(kind: 'start' | 'done' | 'stop' = 'done') {
  const audio = ctx()
  if (!audio) return
  if (audio.state === 'suspended') void audio.resume()

  const notes = kind === 'done' ? [523.25, 659.25, 783.99] : kind === 'start' ? [392, 523.25] : [392, 329.63]
  const now = audio.currentTime

  notes.forEach((frequency, index) => {
    const osc = audio.createOscillator()
    const gain = audio.createGain()
    osc.type = 'sine'
    osc.frequency.value = frequency
    const start = now + index * 0.09
    gain.gain.setValueAtTime(0.0001, start)
    gain.gain.exponentialRampToValueAtTime(0.14, start + 0.03)
    gain.gain.exponentialRampToValueAtTime(0.0001, start + 0.34)
    osc.connect(gain).connect(audio.destination)
    osc.start(start)
    osc.stop(start + 0.38)
  })
}
