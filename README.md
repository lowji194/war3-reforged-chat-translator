<p align="center">
  <img src="War3ChatTranslator/Assets/AppLogo.png" width="128" alt="War3 Chat Translator Logo" />
</p>

<h1 align="center">War3 Reforged Chat Translator</h1>

<p align="center">
  Real-time chat translator and in-game overlay for <strong>Warcraft III (Classic &amp; Reforged)</strong> — works both in <strong>Host Room (Lobby)</strong> and <strong>In-Game</strong>.
</p>

<p align="center">
  <strong>English</strong> &nbsp;|&nbsp; <a href="README.vi.md">Tiếng Việt</a>
</p>

<p align="center">
  <a href="https://github.com/lowji194/war3-reforged-chat-translator/releases/latest">
    <img src="https://img.shields.io/github/v/release/lowji194/war3-reforged-chat-translator?label=Release&color=c89b3c&style=for-the-badge" alt="Latest Release" />
  </a>
  <a href="https://github.com/lowji194/war3-reforged-chat-translator/releases/download/v1.0.0/War3ChatTranslator-DirectHook-v1.0.0-win-x64.zip">
    <img src="https://img.shields.io/badge/Download-v1.0.0%20Portable%20(Win64)-2ea44f?style=for-the-badge" alt="Download v1.0.0 Portable" />
  </a>
  <img src="https://img.shields.io/badge/OS-Windows%2010%20%2F%2011%20(64--bit)-0078d4?style=for-the-badge" alt="Windows 10/11 64-bit" />
</p>

---

<p align="center">
  <img src="docs/preview-ui.png" width="380" alt="War3 Chat Translator Interface" />
</p>

## What It Does

**War3 Reforged Chat Translator** helps you read and chat effortlessly with international players in **Warcraft III** without alt-tabbing to a translator app:

- **Instant Chat Translation (Lobby & In-Game):** Automatically translates incoming chat from Allies, All, Observers, Private messages, and Host Room lobbies without slow screen capture.
- **In-Game Chat Overlay:** Shows translated chat cleanly over the game for 15 seconds and gently fades out — never blocking your mouse clicks or interrupting gameplay. Choose between:
  - **Boxed overlay:** Classic dark Warcraft-themed frame.
  - **Text only:** Transparent background with crisp outlined text matching Warcraft III chat legibility.
- **Quick Reply (`Shift + Enter`):** Type in your own language (with full accent/Unicode support) and send the translated message straight into the game or host room chat, while keeping `Enter` free for normal game chat.
- **Smart Self-Chat Filter:** Add your player name to skip translating your own messages, plus automatic filtering for messages sent from the tool.
- **Flexible AI & Auto-Backup:** Works with **Google Gemini** (free tier available) and optional **AI Custom** endpoints, automatically switching to your backup AI if the primary provider fails.
- **Clean & Convenient UI:** Compact Warcraft-styled window with **Pin to corner**, **VI / EN** interface switch, chronological chat history (newest at the bottom with auto-scroll), and a **Test Translate** button.

---

## Download

- **Latest Release Page:** [GitHub Releases (Latest)](https://github.com/lowji194/war3-reforged-chat-translator/releases/latest) *(all versions: [Releases](https://github.com/lowji194/war3-reforged-chat-translator/releases))*
- **Direct Download (`v1.0.0` Portable Win64):** [Download Portable Archive (v1.0.0)](https://github.com/lowji194/war3-reforged-chat-translator/releases/download/v1.0.0/War3ChatTranslator-DirectHook-v1.0.0-win-x64.zip)

---

## How to Get a Free Gemini API Key

You only need a Google account to get a free **Gemini API key** in about 1 minute:

1. Visit **Google AI Studio** at **https://aistudio.google.com/** and sign in with your Google account.
2. Select **Get API key** in the menu, then click **Create API key**.
3. Choose an existing project or click **Create API key in new project**.
4. Copy the key that appears (it starts with `AIza...`) and keep it private.
5. Open **War3 Reforged Chat Translator** → go to the **AI Settings** tab → paste it into **Gemini API key** → choose a model from the auto-loaded list → click **Save & Test**.

---

## How to Use

1. **Download & Extract:** Download the portable `.zip` from [GitHub Releases](https://github.com/lowji194/war3-reforged-chat-translator/releases/latest), extract it anywhere, and launch the app.
2. **Display Mode Tip:** In Warcraft III **Options → Video**, set **Window Mode** to **Windowed (Fullscreen) / Borderless** or **Windowed** so the overlay can appear on top of the game.
3. **Configure Languages & Name:** Open the **AI Settings** tab:
   - **Incoming target language:** The language you want to read (e.g., `English`, `Vietnamese`).
   - **Outgoing target language:** The language sent to teammates/opponents (e.g., `English`, `Chinese`, `Korean`).
   - **Excluded player name(s):** Enter your in-game name or BattleTag (e.g., `YourName` or `YourName#1234`) so the tool ignores your own chat.
   - *(Optional)* Set up **AI Custom** as a primary or backup AI if you use another OpenAI-compatible service.
4. **Test & Start:** Click **Test Translate** to verify translation works, then return to the **Chat** tab and turn on **Watch** (and **Overlay** if you want on-screen subtitles).
5. **Pin to Corner:** Click the **Pin** button next to Donate to keep the tool docked neatly at the bottom-right corner on top of your screen.

## Hotkeys

| Hotkey / Action | What Happens |
| :--- | :--- |
| `Shift + Enter` *(while Warcraft III is active)* | Opens the translator input box to type, translate, and send into match or host room chat |
| `Enter` *(while Warcraft III is active)* | Opens and sends native Warcraft III chat normally |
| `Esc` *(in translator input box)* | Clears your draft and returns focus to Warcraft III |
| **Translate & Send** button | Translates what you typed inside the tool and sends it directly into Warcraft III |

> **Important Notes:**
> - **Best in Windowed Mode:** This tool is designed for running Warcraft III in **Windowed** or **Windowed (Fullscreen) / Borderless** mode so both the on-screen Overlay and the pinned tool window stay visible without minimizing the game.
> - **Privacy:** API keys are saved locally on your Windows user profile and are never shared anywhere except to the AI provider you configure.

---

## Donate

<div align="center">
<a href="https://theloi.io.vn/pay/"><picture><source media="(prefers-color-scheme: dark)" srcset="https://theloi.io.vn/pay/embed/header-dark.svg?lang=en"><img src="https://theloi.io.vn/pay/embed/header-light.svg?lang=en" alt="Support open source" width="100%"></picture></a>

<a href="https://theloi.io.vn/pay/?tier=banh-mi"><picture><source media="(prefers-color-scheme: dark)" srcset="https://theloi.io.vn/pay/embed/banh-mi-dark.svg?lang=en"><img src="https://theloi.io.vn/pay/embed/banh-mi-light.svg?lang=en" alt="Treat a banh mi – 10,000 VND" width="48%"></picture></a>
<a href="https://theloi.io.vn/pay/?tier=ca-phe"><picture><source media="(prefers-color-scheme: dark)" srcset="https://theloi.io.vn/pay/embed/ca-phe-dark.svg?lang=en"><img src="https://theloi.io.vn/pay/embed/ca-phe-light.svg?lang=en" alt="Buy a coffee – 25,000 VND" width="48%"></picture></a>

<a href="https://theloi.io.vn/pay/?tier=pho"><picture><source media="(prefers-color-scheme: dark)" srcset="https://theloi.io.vn/pay/embed/pho-dark.svg?lang=en"><img src="https://theloi.io.vn/pay/embed/pho-light.svg?lang=en" alt="Treat a bowl of pho – 50,000 VND" width="48%"></picture></a>
<a href="https://theloi.io.vn/pay/?tier=bua-an"><picture><source media="(prefers-color-scheme: dark)" srcset="https://theloi.io.vn/pay/embed/bua-an-dark.svg?lang=en"><img src="https://theloi.io.vn/pay/embed/bua-an-light.svg?lang=en" alt="Treat a nice meal – 100,000 VND" width="48%"></picture></a>

<a href="https://theloi.io.vn/pay/?tier=tuy-tam"><picture><source media="(prefers-color-scheme: dark)" srcset="https://theloi.io.vn/pay/embed/tuy-tam-dark.svg?lang=en"><img src="https://theloi.io.vn/pay/embed/tuy-tam-light.svg?lang=en" alt="Custom support" width="48%"></picture></a>

<a href="https://theloi.io.vn/pay/"><picture><source media="(prefers-color-scheme: dark)" srcset="https://theloi.io.vn/pay/embed/footer-dark.svg?lang=en"><img src="https://theloi.io.vn/pay/embed/footer-light.svg?lang=en" alt="VietQR, PayPal and USDT" width="100%"></picture></a>
</div>
