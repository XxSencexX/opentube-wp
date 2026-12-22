# OpenTube WP

An open-source YouTube client shell for Windows 10 Mobile and other UWP-capable Windows devices.

OpenTube WP uses the official YouTube Data API v3 for search and metadata, and hands video playback to the device browser. It is an independent client and is not affiliated with Google or YouTube.

## Status

This repository is an MVP foundation: search, result rendering, and browser playback handoff are implemented. YouTube API access requires a key supplied by the user at runtime. The old Windows Phone 8.x app platform is discontinued; this project targets Windows 10/UWP-compatible devices.

## Build

1. Install Visual Studio 2022 with the **Universal Windows Platform development** workload.
2. Open `OpenTube.WP.sln`.
3. In `MainPage.xaml.cs`, replace `YOUR_YOUTUBE_DATA_API_KEY` with your own key, or add a secure settings screen before shipping.
4. Select an x86 or ARM target and deploy to a Windows 10 Mobile/UWP device or emulator.

The API key should not be committed to a public repository. For production, store it in encrypted app settings or use a small server-side proxy with appropriate quota controls.

## Legal and platform notes

This is a third-party client. YouTube, the YouTube logo, and related marks belong to Google LLC. You must comply with the [YouTube API Services Terms of Service](https://developers.google.com/youtube/terms/api-services-terms-of-service) and applicable platform policies. The project does not download, decrypt, or circumvent protected media.

## License

MIT. See [LICENSE](LICENSE).
