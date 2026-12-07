# Just Drive
You cannot slow down and you cannot stop! Drive around the city in this 3D Unity game.

[Play it in your browser](https://just-drive.joshuabooth.workers.dev).

Note: the game needs a keyboard and mouse.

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

Unity 6000.6.12f1, with Web Build Support for the browser build.

## Installation

```sh
git clone git@github.com:joshua-booth/just-drive.git
cd just-drive
pnpm install
```

## Usage

Open the project in Unity Hub with the correct unity version.

### Building for the web

Open File > Build Profiles, pick WebGL and build to `Builds/web`. Or, with the Unity CLI:

```sh
unity build --profile WebGL -o Builds/web
```

Note: browsers won't load the game from a `file://` address, so serve the folder to try it, for example with `python3 -m http.server -d Builds/web`.

### Deploying

The game is hosted on Cloudflare Workers. After building for the web, run:

```sh
pnpm wrangler login # once
pnpm run deploy
```

Note: Cloudflare rejects any file over 25 MiB, so keep an eye on `Build/web.data.unityweb`.

### Building for desktop

Open File > Build Profiles, pick Windows or macOS and build.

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
