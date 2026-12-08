# Third-party notices

## EBML variable-size integer support

Parts of the VInt decoder, value type, and tests originated in Stef Heyenrath's
contribution [9bcdb44](https://github.com/tedd/Tedd.SpanUtils/commit/9bcdb44ff5e6e044fb6c34f06561f3155a4e1bae)
(9 January 2021). Substantially matching source and test vectors were published
by the same author under the MIT license two days later in
[StefH/Matroska, commit 68912dafde5ff90a58afe1ff766e51938971f98b](https://github.com/StefH/Matroska/tree/68912dafde5ff90a58afe1ff766e51938971f98b).

Applicable source paths at that revision:

- `src/Span.ReaderWriter/SpanReader.cs` (ReadVInt)
- `src/Span.ReaderWriter/VInt.cs` (VInt, GetSize and ToString)
- `tests/Span.ReaderWriter.Tests/SpanReaderTests.cs` (VInt tests)

The active writer has been replaced with a separate implementation based on
[RFC 8794, sections 4 and 6](https://www.rfc-editor.org/rfc/rfc8794.html).
The historical v1 source snapshot is retained under its original LGPL license
in [archive/v1](archive/v1/LICENSE), and is not included in the NuGet package.

### MIT license (Stef Heyenrath)

MIT License

Copyright (c) 2021 Stef Heyenrath

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
