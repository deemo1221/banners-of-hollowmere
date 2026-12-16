# Hollowmere AI council dashboard

A single HTML file that runs a three-model council for developing **Banners of Hollowmere** ([deemo1221/banners-of-hollowmere](https://github.com/deemo1221/banners-of-hollowmere)). ChatGPT and Gemini do almost all of the reading and writing. Claude reads only a short digest and the exact patch, makes the final call on what gets added, and proposes approved code changes to GitHub as a pull request that waits for a person to merge.

There is nothing to install. The same file works in two places:

- **Inside claude.ai** ([the dashboard on claude.ai](https://claude.ai/artifact/W9SFPCnh5S8tCVb91XbVXQ), private to the owner until shared): Claude runs on your own claude.ai plan, with no API key and no per-token bill. After changing `dashboard.html`, update that copy too so the two stay the same.
- **Anywhere else** (`dashboard/dashboard.html` opened in a browser, or on this repository's GitHub Pages site): keys and GitHub work, and Claude's steps are copied and pasted into claude.ai.

## Running on your own accounts, without paid APIs

### Fully automatic (free Gemini)

Outside claude.ai (the file or GitHub Pages), press **Set up fully automatic runs (free Gemini)** under the request box, or **Make it fully automatic (free Gemini)** at the top of Settings, then paste a free key from [aistudio.google.com/apikey](https://aistudio.google.com/apikey). Gemini then does every helper step on two free models: `gemini-flash-latest` as Gemini and `gemini-flash-lite-latest` in ChatGPT's place (drafting the second take, critiquing and merging), so the two drafts still come from different models. A run goes from your request to Claude's decision with nothing to paste. Claude still makes the decision: automatically with an Anthropic API key, otherwise with one paste into claude.ai at the end. The two models have separate free quotas, and the dashboard waits and retries when either says to slow down. Change either model in Settings (**Model** and **Model when Gemini does ChatGPT's steps**).

Typing into the ChatGPT and Gemini websites for you isn't possible: those sites don't allow automated chatting, and a page can't reach into another site's tab. That is why the automatic setup uses Gemini's free API instead. It isn't available inside claude.ai, where the page can't reach Google.

### Choosing each model yourself

Open **Settings & accounts** and choose how each model is reached:

| Model | Inside claude.ai | Outside claude.ai |
|---|---|---|
| Claude | **Your claude.ai plan** (default). The page asks Claude directly; the first call asks you to allow it. | **Copy and paste into claude.ai** (default), or an Anthropic API key. |
| ChatGPT | **Copy and paste into your free ChatGPT** (default), or **Let Claude do ChatGPT's steps**. | **Copy and paste** (default), **Let Gemini do ChatGPT's steps** (free key, automatic), or an OpenAI API key. |
| Gemini | **Copy and paste into your free Gemini** (default), or **Let Claude do Gemini's steps**. | **Free Google AI Studio key** (default), or copy and paste. |

- **Copy and paste.** ChatGPT's free plan has no API, so for each ChatGPT step the dashboard shows the prompt with a **Copy prompt** button and an **Open ChatGPT** link. Paste it into a new chat, paste the whole reply back into the box, and press **Use this reply** (or **Skip this step**). The same works for Gemini (gemini.google.com) and for Claude outside claude.ai (claude.ai/new). Token counts for these steps are estimates (about 4 characters a token). If a chat says a prompt is too long, lower **Code excerpt characters helpers read** in Settings.
- **Free Gemini key.** Get one at [aistudio.google.com/apikey](https://aistudio.google.com/apikey) with your Google account; no billing is needed. The default model is `gemini-flash-latest`. The free tier has per-minute and per-day limits, and which models it covers changes, so press **Load model lists from my keys** to see what your key can use. When Gemini answers 429 or 503, the dashboard waits as long as Gemini asks (or 15, 30, 45 seconds) and retries up to 3 times; when a model has no free quota left it says so.
- **Let Claude do a helper's steps.** Inside claude.ai you can have Claude stand in for ChatGPT or Gemini, so a run needs no pasting at all. Those steps count towards Claude on the meter and use your claude.ai limits. **Claude answer depth** (quick, default, complex) sets how hard Claude works on your plan; the final decision and planning use it as set, and the helper steps it stands in for use at most default.
- **Fewer pastes.** Untick **Let a helper scout the code** to have the dashboard pick the code by keywords instead, and untick **Helpers critique each other** to skip the two critique steps. A Lean run with both off and both helpers on copy and paste is about 4 pastes.
- **GitHub inside claude.ai.** Pages inside claude.ai can't reach any other website, so there the dashboard can't sync from GitHub or open pull requests. Press **Load files from my computer** and pick your local `banners-of-hollowmere` folder (run `git pull` first); it reads the README, CHANGELOG, MODELS.md, notes and `index.html` and never uploads them. When Claude approves, press **Copy pull-request request for Claude Code** and paste it into a Claude Code session with this repo, which opens the pull request (it is told not to merge), or press **Download changed files** and commit them yourself. Outside claude.ai, GitHub works exactly as before.

## Quick start

1. Open **Settings & accounts** and pick how each model is reached (see above). Outside claude.ai, add a GitHub token for pull requests (see [GitHub token](#github-token)). The repository is already set to `deemo1221/banners-of-hollowmere` on `main`.
2. Press **Sync from GitHub** in the Game repo card (inside claude.ai: **Load files from my computer**). This loads the README, CHANGELOG, MODELS.md, notes and `index.html` into the page and indexes every function in the game. No model is called and no tokens are used.
3. Press **Rebuild brief with a helper**. Gemini (or ChatGPT) reads the README, the latest changelog entries and the notes, and writes a 500 to 800 word game brief. You can edit it. Claude never writes the brief.
4. Type what you want in **Ask the council**, pick the kind of work and press **Run council** (or Ctrl/Cmd+Enter).

To try it without any accounts, tick **Demo mode** in Settings. Demo mode gives fake answers, makes no model calls and opens no pull requests.

## Game context: keeping models to real mechanics

[GAME_CONTEXT.md](../GAME_CONTEXT.md) at the repo root lists every mechanic and concept in the game, the design pillars, canonical names, the code layout, and a list of things that do **not** exist (no resources but gold, no direct hero control, no player-built walls and so on). The dashboard loads it with the other files when it syncs or loads your folder; the Game repo card shows whether it was found.

- The helpers that draft, critique, merge and fix get the whole document. The scout, the digest writer and Claude get its key parts: the rules, the design pillars, the glossary and the "does not exist" list. On the API route Claude's part is cached with the brief.
- Every helper is told to build only on mechanics in the context, the brief or the code excerpts, and to put **NEW:** in front of anything that doesn't exist yet. Critiques look for mechanics a draft assumes exist. The digest has a **NEW MECHANICS** heading. Claude approves only what builds on real mechanics or adds the new ones in the patch.
- **Game context document** in Settings switches between that split (default), the full document to every model (longer prompts), or not sending it.
- The full document is about 53,000 characters. That makes the helper prompts long. The automatic free-Gemini setup handles it easily, but if a free chat refuses a pasted prompt as too long, lower **Code excerpt characters helpers read** or choose **Don't send it**.

## How a run works

The default **Lean** route uses one Claude call:

| Step | Who | What it does |
|---|---|---|
| Load the game | Dashboard | Syncs from GitHub if the page has no copy yet. No tokens. |
| Scout | Gemini | Gets only the list of function names, data table names (`MT`, `LT`, `WILD_KINDS` and the like, with their sizes), README headings and file names, and picks the functions, tables, README sections and files the task needs. It also writes the approach and one short task per helper, and for a code change judges whether the ask is too big for one run and, if so, proposes ordered steps. If its reply is cut off, the dashboard keeps whatever lists did arrive instead of falling back to a keyword guess. |
| Cut out excerpts | Dashboard | Copies those functions, tables and sections out of the real files, character for character. Names are matched exactly, then ignoring case, then by a unique partial match; the step lists what it cut and any names it couldn't find. No tokens. |
| Drafts | ChatGPT and Gemini | Each writes a full proposal from the excerpts, with the code change if one is needed. |
| Cross-critique | ChatGPT and Gemini | Each reviews the other's draft: bugs, wrong assumptions about the code, canon conflicts, balance problems and missing README or CHANGELOG changes. |
| Merge | ChatGPT | Combines the drafts and the critiques into one candidate. |
| Check the patch | Dashboard | Applies every block to the synced files. Each SEARCH must match exactly once, README.md must be changed, and CHANGELOG.md must be changed when any other file is. No tokens. It reads blocks with the path on the SEARCH line (as asked), the path on its own line above, inside code fences, or with `<` and `>` escaped. |
| Fix the patch | ChatGPT | If the check fails, the problems go back to the helper (2 tries by default). Claude never pays for a broken patch. |
| Digest | Gemini | Writes a digest of at most 220 words for Claude: what it does, fit with the game, open risks, where the helpers disagreed, files touched. |
| Final decision | Claude | Reads the digest, the check result and the patch (up to 14,000 characters), and answers **approve**, **revise** or **reject**, with the additions for the canon and the pull request title and summary. It can add a few small fixes of its own as extra blocks. |
| Pull request | Dashboard | When Claude approves a patch that applies, the dashboard opens the pull request (see below). |

The other routes:

- **Claude plans** adds a small Claude call that splits the work between the helpers after the scout step (2 Claude calls).
- **Helpers only** runs everything except Claude. Nothing is added to the canon and no pull request can be opened. Press **Ask Claude to judge it** afterwards to send the result to Claude.

**Result** picks between a code change for a pull request and design only. It switches to design only by itself for story, level and art work; you can change it back.

When Claude answers **revise**, press **Send back to the helpers**. The merger reworks the candidate with Claude's notes, the patch is checked again, Gemini writes a new digest and Claude decides again.

## Big asks, cut-off replies and the brief

- **Big asks are split into batches.** When a code-change request asks for more than 5 things at once ("create 20 new and unique monsters"), Run council offers to split it: **Split into 4 runs of up to 5**, or **Run it as one anyway**. Each batch is a full council run that Claude judges. An approved batch is applied to the in-memory copy of the files, so the next batch sees it, builds on it and adds to the same CHANGELOG entry. When every batch is approved, the dashboard combines them into **one** change and opens one pull request (if that's turned on). If Claude doesn't approve a batch, the run pauses. Use **Send back to the helpers**, then **Continue batches**, or **Stop and combine what was approved**, or **Cancel the batch run**. Change the batch size in Settings (0 turns it off). Only a count of things to make is counted, such as "create 20 monsters" or "add 12 skills". Times, ranges and amounts are not, so "destroyed at about 13-15 minutes", "after 20 minutes", "20 hp" or "10 to 15 percent" never trigger a split.
- **Any ask that is too big is split into steps.** For a code change, the scout also judges how big the request is. When doing it well would need more than about 6,000 words of new code and docs in one reply (a whole new system, or many new things at once), it proposes 2 to 5 ordered steps: data first, then behaviour, then UI, art and docs, each a complete change that works on its own. Run council then shows **Split into N steps** with the steps listed, or **Run it as one anyway** (which reuses the scout's pick, so nothing is asked twice). Steps run exactly like batches: Claude judges each one, each sees the ones before, the helpers are told which steps come later so they don't jump ahead, and the approved steps end in **one** pull request. Counted asks ("20 monsters") still split by count. The same batch setting turns this off (0).
- **Cut-off replies are caught.** Gemini's thinking counts toward its output limit, so a reply can stop mid-word. The dashboard reads Gemini's and OpenAI's "hit the limit" signals, asks once more with twice the room, and marks the step in red if it is still cut off. The verdict then says how many steps were cut off.
- **No brief yet?** Runs use the design pillars, core loop and code map from `GAME_CONTEXT.md` as the brief until you press **Rebuild brief with a helper**, and the brief card says so.

## Saving Claude's tokens

On your claude.ai plan there is no per-token bill, but these still keep Claude inside your plan's usage limits. Prompt caching, effort and the server-side fallback apply only to the Anthropic API key route.

- Claude never reads the game files, the README or the drafts. It reads a digest, the check result and the patch.
- Scouting, drafting, critique, merging, patch fixing, digests and the brief all run on the helpers.
- Broken patches are caught by the dashboard and fixed by the helpers before Claude sees them.
- The game brief is the first part of every Claude prompt and is sent with prompt caching, so after the first call it is read at a small fraction of the input price (see `cached` on the Claude meter). Claude no longer rewrites the brief after each decision, which kept invalidating the cache. The cache lasts 5 minutes by default; choose 1 hour in Settings if your runs are far apart. A brief under about 400 words is too short to be cached, which is harmless.
- Claude runs at **low** effort by default. Raise it in Settings if verdicts feel shallow.
- Each run shows its token split and Claude's share. The meter warns when Claude goes over the limit you set (20% by default).
- Settings to tune: the digest length, how many patch characters Claude reads, how much code the helpers read, whether helpers critique each other, and how many patch-fix tries they get.

## Pull requests

When Claude approves a code change and the patch applies, the dashboard:

1. Reads the current head of the base branch. If `main` has moved since the run, it fetches the changed files again and re-applies the patch; it stops if the patch no longer applies.
2. Uploads the changed files and makes one commit on top of `main`.
3. Creates a new branch named `council/<title>-<id>`.
4. Opens a pull request titled like the repo's own (`0.90.4: Short title`, taking the version from the new changelog entry), with Claude's summary and verdict, the approved additions, the files changed and the request.

The dashboard **never merges** and never pushes to the base branch. The pull request waits for you. Settings can open pull requests as drafts, or turn off opening them automatically, in which case press **Open pull request**. Run history marks runs that opened a pull request, with a link to it.

Every change must update the README (the project rule): the helpers are told to include a README.md block, and a patch without one fails the check and cannot be proposed.

## GitHub token

Create a fine-grained personal access token at GitHub → Settings → Developer settings → Fine-grained tokens:

- **Repository access:** only `banners-of-hollowmere`.
- **Permissions:** Contents: read and write; Pull requests: read and write.

Without a token the dashboard can still sync this public repo. GitHub allows 60 anonymous API calls an hour; when that runs out it reads the README, CHANGELOG and `index.html` straight from raw.githubusercontent.com instead.

## Keys and privacy

On your claude.ai plan and with copy and paste there are no keys at all; prompts go only where you paste them. Keys go straight from the page to each provider, and the GitHub token only to api.github.com. They stay in the tab unless you tick **Remember keys and token in this browser**. The game files are kept in memory only (`index.html` is too big for browser storage), so after a reload the next run syncs again. Export and Import cover the canon, brief, history and token counts, never keys.

## Settings reference

| Setting | Default | What it does |
|---|---|---|
| How Claude / ChatGPT / Gemini is reached | your plan inside claude.ai, else copy and paste / copy and paste / copy and paste inside claude.ai, else free AI Studio key | See [Running on your own accounts](#running-on-your-own-accounts-without-paid-apis). Options a host can't use are greyed out. Older saves with an API key keep using it outside claude.ai. |
| Claude answer depth | default | quick, default or complex, for Claude on your plan. |
| Game context document | full to the helpers, key rules to Claude | What part of GAME_CONTEXT.md each model gets, or off. See [Game context](#game-context-keeping-models-to-real-mechanics). |
| Let a helper scout the code | on | Off: the dashboard picks code by keywords, one fewer step. |
| Planner model / Final-decision model | `claude-sonnet-5-5` / `claude-opus-5-5` | Claude models for planning and judging, API key route only. |
| Claude effort | low | Thinking effort on Claude calls. |
| Brief cache lifetime | 5 minutes | Prompt-cache lifetime for the brief, or off. |
| Server-side fallback | on | Retries a declined Claude request on another Claude model. Turn it off if your account or model rejects it. |
| ChatGPT / Gemini model | `gpt-5.6-luna` / `gemini-flash-latest` | Helper models for the key routes. **Load model lists** fills the pickers from your keys. |
| Model when Gemini does ChatGPT's steps | `gemini-flash-lite-latest` | The second free Gemini model, used when ChatGPT is set to **Let Gemini do ChatGPT's steps**. |
| Owner / Repository / Base branch | `deemo1221` / `banners-of-hollowmere` / `main` | Where the game lives and where pull requests go. |
| Open the pull request as soon as Claude approves | on | Otherwise press the button yourself. |
| Open pull requests as drafts | off | |
| Helpers critique each other | on | |
| Helper patch-fix attempts | 2 | |
| Digest length for Claude | 220 words | |
| Patch characters Claude reads | 14,000 | Longer patches are trimmed for Claude; the dashboard still checks all of it. |
| Code excerpt characters helpers read | 36,000 | Functions are cut at 9,000 characters each and data tables at 12,000. |
| Split big asks into batches of | 5 | Asks for more than this many things (for example "20 new monsters") are offered as batches. 0 turns it off. |
| Helper / Claude max output tokens | 8,192 / 4,000 | A reply that hits the limit is asked for again once with twice the room (key routes only). The scout gets 4,096 and the digest 2,048. |

## Changes

### Count check ignores times and amounts (2026-12-16)

- The batch offer no longer reads times, ranges or amounts as a count of things to make. Before, "destroyed at about 13-15 minutes" was split into 3 batches of "items 1 to 5 of the 15". A number now counts only when a word like create, add, make, design, want or new comes right before it, and never when it is part of a range or followed by a unit such as minutes, seconds, levels, waves, hp, damage or percent.

### Fixes from a 20-monster run (2026-12-16)

- The patch check now reads blocks whose path is on the line above `<<<<<<< SEARCH`, blocks in code fences and blocks with `&lt;`/`&gt;` escapes. Before, it said "no SEARCH/REPLACE blocks" for all of these.
- The scout's reply has more room (4,096 tokens), its tasks are kept short, and a cut-off reply still keeps the picks that arrived. Before, a cut-off reply fell back to a keyword guess that picked unrelated code (night lighting, sound).
- The scout can pick data tables such as `MT` (monster types), `LT` (lairs) and `WILD_KINDS`, and helpers see their real contents. Names are matched more loosely, and the step shows what it couldn't find.
- Replies that hit the output limit are retried once with twice the room. The digest gets 2,048 tokens instead of 900.
- Big asks can be split into batches that end in one combined pull request.
- Any code change the scout judges too big for one run can be split into ordered steps, run like batches into one pull request.
- With no brief, runs fall back to `GAME_CONTEXT.md`.

### Game context document (2026-12-16)

- New `GAME_CONTEXT.md` at the repo root describes every current mechanic, the design, canonical names and what does not exist. The dashboard loads it and sends it to the models (full to the helpers, the key parts to Claude), tells them to label anything new with **NEW:**, checks for invented mechanics in the critique, digest and Claude's decision, and shows on the Game repo card whether it was loaded.
- New setting: **Game context document**.

### Fully automatic on free Gemini (2026-12-16)

- New **Let Gemini do ChatGPT's steps** option and a one-click **fully automatic (free Gemini)** setup: with a free AI Studio key, Gemini runs every helper step on two free models (`gemini-flash-latest` and `gemini-flash-lite-latest`), so nothing needs pasting until Claude's decision.
- New setting: **Model when Gemini does ChatGPT's steps**.

### Free accounts and your claude.ai plan (2026-12-16)

- Claude can run on your own claude.ai plan when the dashboard is opened inside claude.ai: no Anthropic key. Outside claude.ai, Claude's steps can be copied and pasted into claude.ai.
- ChatGPT and Gemini can run on free accounts by copy and paste: each step shows the prompt, a Copy button, a link to the chat, and a box for the reply.
- Gemini's default is a free Google AI Studio key with `gemini-flash-latest`, and it now waits and retries when the free tier says to slow down.
- Inside claude.ai, Claude can do ChatGPT's or Gemini's steps instead, so a run needs no pasting.
- New **Load files from my computer** to read the repo from a local folder (the only way inside claude.ai, where GitHub can't be reached), plus **Copy pull-request request for Claude Code** and **Download changed files** in place of opening the pull request there.
- New settings: how each model is reached, Claude answer depth, and an option to skip the scout step. **Settings & keys** is now **Settings & accounts**. Paid API keys still work outside claude.ai.

### Renamed (2026-12-16)

- The dashboard file is now `dashboard/dashboard.html` (was `dashboard/index.html`), so it isn't confused with the game's `index.html`.

### Hollowmere update (2026-12-16)

- Built around the game: the dashboard syncs the repo, indexes the 451 functions in `index.html` and the README sections, and a helper writes the game brief.
- New pipeline: Gemini scouts, both helpers draft and critique each other, ChatGPT merges, the dashboard checks the patch, the helpers fix it, Gemini writes a digest, and Claude makes one decision.
- New routes: **Helpers only** (no Claude calls) with **Ask Claude to judge it** afterwards; **Planned** is now **Claude plans**.
- Code changes are SEARCH/REPLACE blocks, checked against the real files, with README.md and CHANGELOG.md changes required.
- Claude can approve, ask for a revision (sent back to the helpers) or reject, and add small fixes of its own.
- Pull requests through a GitHub token: branch, one commit and a pull request. No merging.
- Prompt caching for the brief on Claude calls, Claude effort set to low, cached tokens shown on the meter and costed at a tenth of the input price.
- New kind of work: Docs / README. The default Claude limit is now 20% of tokens.
- Earlier saves keep their canon and history; the old summary becomes the brief.
