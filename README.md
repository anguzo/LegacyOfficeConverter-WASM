# LegacyOfficeConverter-WASM

Legacy Office document converter to modern formats (e.g., .doc to .docx) using .NET Native AOT WebAssembly and DocSharp.

Created using [componentize.wasi.cli](https://github.com/bytecodealliance/componentize-dotnet) template.
Uses modified version of [DocSharp](https://github.com/anguzo/DocSharp/tree/feat/SharpZipLib) that replaces `System.IO.Compression` with [SharpZipLib](https://github.com/icsharpcode/SharpZipLib) for ZIP operations, compatible with Native AOT WASM.

## Build
```bash
dotnet build -c Release
pnpx @bytecodealliance/jco transpile ./bin/Release/net10.0/wasi-wasm/publish/LegacyOfficeConverter.wasm -o ./dist --minify
```

## Run
```bash
pnpm install
node index.js
```

## Compress ./dist further (12.5 MB -> 2.7 MB)
```bash
pnpx gzipper compress --brotli ./dist ./compressed
```

## Additional info

- https://github.com/dotnet/runtimelab/tree/feature/NativeAOT-LLVM/docs/using-nativeaot
- https://code.soundaranbu.com/state-of-nativeaot-net10
- https://medium.com/@jacobscottmellor/webassembly-net-ea29c65c11a5
- https://platform.uno/blog/the-state-of-webassembly-2025-2026/