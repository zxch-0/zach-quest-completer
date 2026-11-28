use serde::{Deserialize, Serialize};

#[derive(Debug, Clone, Serialize, Deserialize)]
pub struct GameExecutable {
    pub os: String,
    pub name: String,
}

#[derive(Debug, Clone, Serialize, Deserialize)]
#[serde(rename_all = "camelCase")]
pub struct Game {
    pub id: String,
    pub name: String,
    pub aliases: Vec<String>,
    pub executables: Vec<GameExecutable>,
    pub icon: Option<String>,
    pub hook: bool,
}

#[derive(Debug, Deserialize)]
struct RawGame {
    id: Option<String>,
    name: Option<String>,
    aliases: Option<Vec<String>>,
    executables: Option<Vec<RawExecutable>>,
    icon: Option<String>,
    hook: Option<bool>,
}

#[derive(Debug, Deserialize)]
struct RawExecutable {
    os: Option<String>,
    name: Option<String>,
}

pub fn parse(payload: &[u8]) -> Result<Vec<Game>, String> {
    let raw: Vec<RawGame> = serde_json::from_slice(payload).map_err(|err| err.to_string())?;
    let mut games = Vec::with_capacity(raw.len());

    for entry in raw {
        let (Some(id), Some(name)) = (entry.id, entry.name) else {
            continue;
        };

        let executables: Vec<GameExecutable> = entry
            .executables
            .unwrap_or_default()
            .into_iter()
            .filter_map(|executable| match (executable.os, executable.name) {
                (Some(os), Some(name)) if !name.trim().is_empty() => Some(GameExecutable { os, name }),
                _ => None,
            })
            .collect();

        if executables.is_empty() {
            continue;
        }

        games.push(Game {
            id,
            name,
            aliases: entry.aliases.unwrap_or_default(),
            executables,
            icon: entry.icon,
            hook: entry.hook.unwrap_or(false),
        });
    }

    games.sort_by(|a, b| a.name.to_lowercase().cmp(&b.name.to_lowercase()));
    Ok(games)
}
