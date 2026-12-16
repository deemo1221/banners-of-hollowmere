# Hollowmere AI council dashboard

A single HTML file that runs a three-model council for developing **Banners of Hollowmere** ([deemo1221/banners-of-hollowmere](https://github.com/deemo1221/banners-of-hollowmere)). ChatGPT and Gemini do almost all of the reading and writing. Claude reads only a short digest and the exact patch, makes the final call on what gets added, and proposes approved code changes to GitHub as a pull request that waits for a person to merge.

Open `dashboard/dashboard.html` in a browser, or `dashboard/dashboard.html` on this repository's GitHub Pages site. There is nothing to install, and nothing is sent anywhere until you add keys.

## Quick start

1. Open **Settings & keys** and add your Anthropic, OpenAI and Google keys, plus a GitHub token (see [GitHub token](#github-token)). The repository is already set to `deemo1221/banners-of-hollowmere` on `main`.
2. Press **Sync from GitHub** in the Game repo card. This loads the README, CHANGELOG, MODELS.md, notes and `index.html` into the page and indexes every function in the game. No model is called and no tokens are used.
3. Press **Rebuild brief with a helper**. Gemini (or ChatGPT) reads the README, the latest changelog entries and the notes, and writes a 500 to 800 word game brief. You can edit it. Claude never writes the brief.
4. Type what you want in **Ask the council**, pick the kind of work and press **Run council** (or Ctrl/Cmd+Enter).

To try it without keys, tick **Demo mode** in Settings. Demo mode gives fake answers, makes no model calls and opens no pull requests.

## How a run works

The default **Lean** route uses one Claude call:

| Step | Who | What it does |
|---|---|---|
| Load the game | Dashboard | Syncs from GitHub if the page has no copy yet. No tokens. |
| Scout | Gemini | Gets only the list of function names, README headings and file names, and picks the functions, README sections and files the task needs. It also writes the approach and one task per helper. |
| Cut out excerpts | Dashboard | Copies those functions and sections out of the real files, character for character. No tokens. |
| Drafts | ChatGPT and Gemini | Each writes a full proposal from the excerpts, with the code change if one is needed. |
| Cross-critique | ChatGPT and Gemini | Each reviews the other's draft: bugs, wrong assumptions about the code, canon conflicts, balance problems and missing README or CHANGELOG changes. |
| Merge | ChatGPT | Combines the drafts and the critiques into one candidate. |
| Check the patch | Dashboard | Applies every block to the synced files. Each SEARCH must match exactly once, README.md must be changed, and CHANGELOG.md must be changed when any other file is. No tokens. |
| Fix the patch | ChatGPT | If the check fails, the problems go back to the helper (2 tries by default). Claude never pays for a broken patch. |
| Digest | Gemini | Writes a digest of at most 220 words for Claude: what it does, fit with the game, open risks, where the helpers disagreed, files touched. |
| Final decision | Claude | Reads the digest, the check result and the patch (up to 14,000 characters), and answers **approve**, **revise** or **reject**, with the additions for the canon and the pull request title and summary. It can add a few small fixes of its own as extra blocks. |
| Pull request | Dashboard | When Claude approves a patch that applies, the dashboard opens the pull request (see below). |

The other routes:

- **Claude plans** adds a small Claude call that splits the work between the helpers after the scout step (2 Claude calls).
- **Helpers only** runs everything except Claude. Nothing is added to the canon and no pull request can be opened. Press **Ask Claude to judge it** afterwards to send the result to Claude.

**Result** picks between a code change for a pull request and design only. It switches to design only by itself for story, level and art work; you can change it back.

When Claude answers **revise**, press **Send back to the helpers**. The merger reworks the candidate with Claude's notes, the patch is checked again, Gemini writes a new digest and Claude decides again.

## Saving Claude's tokens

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

Keys go straight from the page to each provider, and the GitHub token only to api.github.com. They stay in the tab unless you tick **Remember keys and token in this browser**. The game files are kept in memory only (`index.html` is too big for browser storage), so after a reload the next run syncs again. Export and Import cover the canon, brief, history and token counts, never keys.

## Settings reference

| Setting | Default | What it does |
|---|---|---|
| Planner model / Final-decision model | `claude-sonnet-5-5` / `claude-opus-5-5` | Claude models for planning and judging. |
| Claude effort | low | Thinking effort on Claude calls. |
| Brief cache lifetime | 5 minutes | Prompt-cache lifetime for the brief, or off. |
| Server-side fallback | on | Retries a declined Claude request on another Claude model. Turn it off if your account or model rejects it. |
| ChatGPT / Gemini model | `gpt-5.6-luna` / `gemini-3.8-flash` | Helper models. **Load model lists** fills the pickers from your accounts. |
| Owner / Repository / Base branch | `deemo1221` / `banners-of-hollowmere` / `main` | Where the game lives and where pull requests go. |
| Open the pull request as soon as Claude approves | on | Otherwise press the button yourself. |
| Open pull requests as drafts | off | |
| Helpers critique each other | on | |
| Helper patch-fix attempts | 2 | |
| Digest length for Claude | 220 words | |
| Patch characters Claude reads | 14,000 | Longer patches are trimmed for Claude; the dashboard still checks all of it. |
| Code excerpt characters helpers read | 36,000 | |
| Helper / Claude max output tokens | 8,192 / 4,000 | |

## Changes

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
