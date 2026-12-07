# Just Drive
You cannot slow down and you cannot stop! Drive around the city in this 3D Unity game.

[Play it in your browser](https://just-drive.joshuabooth.workers.dev).

Note: the game needs a keyboard and mouse, so it won't work on a phone or tablet.

### Preview

![Just Drive Preview](preview.PNG)

## Main features

- Single player (3rd Person)
- Open world city map
- Increasing difficulty as time goes on
- Car heads up display
- Sound effects
- Custom main menu splash screen
- Pausing

## Controls

- W or the up arrow to speed up
- A and D, or the left and right arrows, to steer
- The mouse to look around
- L to switch the headlights on or off
- R to restart after a crash
- Esc to pause in a browser, or to quit the desktop game

## Requirements

Unity 6000.6.12f1 (Unity 6.6), with Web Build Support for the browser build.

## Installation

```sh
git clone git@github.com:joshua-booth/just-drive.git
cd just-drive
pnpm install
```

`pnpm install` sets up the commit hooks, which check each commit message against the project's gitmoji style.

## Usage

Open the project in Unity Hub with Unity 6000.6.12f1.

### Building for the web

In the editor, open File > Build Profiles, pick the WebGL profile and build to `Builds/web`. Or, from the project folder with the Unity CLI:

```sh
unity build --profile WebGL -o Builds/web
```

The build uses Brotli with the decompression fallback, so any static host can serve the `Builds/web` folder as it is.

Note: browsers won't load the game from a `file://` address, so serve the folder over HTTP to try it, for example with `python3 -m http.server -d Builds/web` and then <http://localhost:8000>.

### Deploying

The web build is hosted on Cloudflare Workers as static files. Build it first, then upload the `Builds/web` folder:

```sh
pnpm wrangler login # once, to sign in to Cloudflare
pnpm run deploy
```

Cloudflare rejects any file over 25 MiB, so keep an eye on `Build/web.data.unityweb` as the game grows.

### Building for desktop

In the editor, open File > Build Profiles, pick Windows or macOS and build.

### Running the desktop build

Locate your built project directory then click on the executable file or run the following command:

```
start "Just Drive.exe"
```
or
```
$ ./"Just Drive.exe"
```


## Author

* [Joshua Booth](https://github.com/Joshua-Booth)
