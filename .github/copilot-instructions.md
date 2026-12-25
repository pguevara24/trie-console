# Copilot Instructions

## Project overview

- This repository contains a small C# console application that reads a text file, builds a trie of words, counts word occurrences, and prints the results in three columns.
- The solution is [trie-console.sln](../trie-console.sln).
- The executable project is [TrieConsole/TrieConsole.csproj](../TrieConsole/TrieConsole.csproj). Application entry points and console behavior are in [TrieConsole/Program.cs](../TrieConsole/Program.cs).
- The trie implementation is in [TrieConsole/Trie.cs](../TrieConsole/Trie.cs).
- The sample input is [TrieConsole/Files/book-war-and-peace.txt](../TrieConsole/Files/book-war-and-peace.txt).

## Technology and commands

- Use the .NET SDK; the project currently targets `net11.0`.
- Run the solution or project with:
  - `dotnet build trie-console.sln -p:Configuration=Debug -p:Platform="Any CPU"`
  - `dotnet run --project TrieConsole/TrieConsole.csproj`
- Run both commands from the repository root.
- This project does not currently contain a test project. If behavior is added or changed, add focused tests for it or clearly state why tests are not applicable.

## Coding conventions

- Keep the existing namespace `TrieConsole`.
- Use modern C# and the existing file-scoped or block-scoped style consistently within the file being edited.
- Prefer clear, descriptive names over abbreviations.
- Keep trie operations explicit and preserve `SortedDictionary<char, Trie>` traversal behavior.
- Preserve case-insensitive word handling and letter-only normalization in `Program.cs` unless a change intentionally updates those rules.
- Use `var` only where the type is obvious; otherwise prefer explicit types.
- Avoid unrelated modernization or broad reformatting.
- Do not commit build output, package caches, or editor-specific files. Do not edit files under `bin/` or `obj/`.

## Console and file behavior

- Treat `TrieConsole/Files/book-war-and-peace.txt` as the application input.
- Preserve the interactive console behavior, including batching, Escape to exit, and the press-Enter prompt.
- When changing file resolution, support both normal execution and debugger-attached execution. Use path APIs and avoid hard-coded absolute paths.
- Keep console output readable and preserve the existing yellow word, blue prompt, green exit prompt, and red error conventions when applicable.

## Validation

- Build with `dotnet build trie-console.sln -p:Configuration=Debug -p:Platform="Any CPU"` before completing a code change.
- Run `dotnet run --project TrieConsole/TrieConsole.csproj` for a basic smoke test when the console behavior or input processing is affected.
- Review `git diff` and report any pre-existing or unrelated working-tree changes that remain.
