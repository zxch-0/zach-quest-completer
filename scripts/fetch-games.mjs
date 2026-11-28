import { mkdirSync, writeFileSync } from 'node:fs'
import { dirname, join, resolve } from 'node:path'
import { fileURLToPath } from 'node:url'

const root = resolve(dirname(fileURLToPath(import.meta.url)), '..')
const output = join(root, 'public', 'games.json')
const endpoint = 'https://discord.com/api/v9/applications/detectable'

const response = await fetch(endpoint, {
  headers: {
    'user-agent': 'Mozilla/5.0 (compatible; ZachFreeOrbs/1.0)',
    accept: 'application/json'
  }
})

if (!response.ok) {
  throw new Error(`Discord responded with ${response.status}`)
}

const raw = await response.json()
const games = raw
  .filter((entry) => entry && entry.id && entry.name && Array.isArray(entry.executables))
  .map((entry) => ({
    id: entry.id,
    name: entry.name,
    aliases: Array.isArray(entry.aliases) ? entry.aliases : [],
    icon: entry.icon ?? null,
    hook: Boolean(entry.hook),
    executables: entry.executables
      .filter((executable) => executable && executable.name && ['win32', 'darwin', 'linux'].includes(executable.os))
      .map((executable) => ({ os: executable.os, name: executable.name }))
  }))
  .filter((entry) => entry.executables.length > 0)
  .sort((a, b) => a.name.localeCompare(b.name))

mkdirSync(dirname(output), { recursive: true })
writeFileSync(output, JSON.stringify(games, null, 0))
console.log(`${games.length} games written to ${output}`)
