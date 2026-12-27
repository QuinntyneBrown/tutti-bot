# ADR 0020: all-MiniLM-L6-v2 with ONNX Runtime

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

[ADR 0007](0007-local-embedding-model.md) names `all-MiniLM-L6-v2` as the first candidate. This record chooses the
file and the runtime, and records what was checked.

## Decision

- Model `sentence-transformers/all-MiniLM-L6-v2` at revision `1110a243fdf4706b3f48f1d95db1a4f5529b4d41`, the
  32-bit `onnx/model.onnx`, on every platform.
- `Microsoft.ML.OnnxRuntime` **1.23.2**, on the CPU. `Microsoft.ML.Tokenizers` 3.0.0 `BertTokenizer`,
  lower case, at most 256 tokens. The host pools the token outputs by their mean and scales to length one.
- The release package holds the two files. The installer and every host start check their digests.
- The recall similarity floor starts at 0.10 and is a setting.

| File | Bytes | SHA-256 |
| --- | --- | --- |
| `onnx/model.onnx` | 90,405,214 | `6fd5d72fe4589f189f8ebc006442dbb529bb7ce38f8082112682524616046452` |
| `vocab.txt` | 231,508 | `07eced375cec144d27c900241f3e339478dec958f92fddbc551f295c992038a3` |

## Checked

Checked on 2026-12-27 against Hugging Face, the NuGet feed and the packages' contents.

| Part | Licence | Platforms and size |
| --- | --- | --- |
| Model | Apache-2.0; the model card lists English only | any |
| ONNX Runtime 1.23.2 | MIT | native library 35 MB `osx-arm64`, 40 MB `osx-x64`, about 14 MB each `win-x64` and `win-arm64` |
| ONNX Runtime 1.24.1 and 1.32.0 | MIT | **no `osx-x64` library** |
| `Microsoft.ML.Tokenizers` 3.0.0 | MIT | managed |

## Measured

Apple M5 Pro, macOS 26.5.1, .NET 10, ONNX Runtime 1.23.2 and 1.32.0, 1-minute load average about 21.

| Measure | 32-bit file | 8-bit `model_qint8_arm64` (23 MB) |
| --- | --- | --- |
| Load | 0.8 to 1.3 s | under 0.1 s |
| One text of about 40 words, median and 95th percentile | 3.4 to 3.8 ms, 9 to 10 ms | 1.9 to 2.8 ms, 5 to 7 ms |
| Right memory ranked first, 8 synthetic questions over 8 memories | 8 of 8 | 8 of 8 |

The right memory scored as low as 0.104 ("Can I eat this satay sauce?" against a peanut allergy). A wrong one
scored as high as 0.253. No floor separates them, so ranking does the work and the floor only drops noise.

Eight questions are a smoke test, not a measure of recall quality. Windows and Intel Macs were not run.

## Reasons

The 32-bit file is one file and one digest for every processor, and its time is small beside a job's delay.
ONNX Runtime 1.23.2 is chosen because later releases drop Intel Macs, which "Windows or macOS" includes.

## Alternatives

Not measured: `multilingual-e5-small` (MIT, 470 MB), `paraphrase-multilingual-MiniLM-L12-v2` (Apache-2.0,
470 MB), `bge-small-en-v1.5` (MIT, 133 MB).

## Consequences

Recall of text in other languages is expected to be poor. ONNX Runtime stays at 1.23.2 until Intel Macs are
dropped or a later release serves them. Changing the model re-indexes every memory.
