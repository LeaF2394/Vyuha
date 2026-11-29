# VYUHA THIRD PARTY NOTICE

> 本文件列出 VYUHA 所引用并随产品分发的第三方二进制组件及其许可信息。
> 版权声明、许可证名称与许可证文本保留英文原文，不作翻译或本地化；
> 说明性文字使用中文，仅为便于阅读，不构成对许可条款的解释或变更。

**编制 / 生效日期**：`2026/11/29`

---

## 1. 适用范围与总体声明

VYUHA（以下简称"本产品"）以二进制形式引用并随附分发下列第三方动态链接库（DLL）。

本产品 **未对上述任何 DLL 的二进制文件进行修改**
：未反编译、未打补丁、未重签名、未重新编译、未替换或裁剪其内容，均按上游发布的原始二进制文件原样引用与分发。各组件的著作权及商标权归其各自权利人所有；本产品对上述组件不主张任何权利，其使用、复制与分发受下表所列许可证条款约束。

| # | 组件                                                    | 随附 DLL                            | 版本             | 许可证（SPDX）                  | 版权归属                                                            | 二进制状态       |
|---|---------------------------------------------------------|-------------------------------------|------------------|---------------------------------|---------------------------------------------------------------------|------------------|
| 1 | Json.NET (Newtonsoft.Json)                              | `Newtonsoft.Json.dll`               | `13.0.2.0`       | `MIT`                           | Copyright (c) 2007 James Newton-King                                | 未修改，原样分发 |
| 2 | .NET Compiler Platform ("Roslyn")                       | `Microsoft.CodeAnalysis.dll`        | `4.600.23.25908` | `Apache-2.0`（见 2.2 核对提示） | Copyright (c) Microsoft Corporation；Copyright (c) .NET Foundation  | 未修改，原样分发 |
| 3 | .NET Compiler Platform ("Roslyn"), C#                   | `Microsoft.CodeAnalysis.CSharp.dll` | `4.600.23.25908` | `Apache-2.0`（见 2.2 核对提示） | Copyright (c) Microsoft Corporation；Copyright (c) .NET Foundation  | 未修改，原样分发 |
| 4 | Mono C# Compiler (MCS / Mono.CSharp)                    | `Mono.CSharp.dll`                   | `4.6.57.0`       | `MIT`（见 2.4 的版本核对提示）  | Copyright (c) Mono Project contributors（以随附版本源码文件头为准） | 未修改，原样分发 |
| 5 | Mono 类库 `Microsoft.CSharp`（dynamic / RuntimeBinder） | `Microsoft.CSharp.dll`              | `4.6.57.0`       | `MIT`（见 2.5 的来源核对提示）  | Copyright (c) Mono Project contributors（以随附版本源码文件头为准） | 未修改，原样分发 |

> 版本号按程序集版本填写，便于后续审计追溯。第 4、5 项版本号一致，二者应来自同一套 Mono 构建产物，详见 2.5。

---

## 2. 逐项声明

### 2.1 Newtonsoft.Json.dll

- **组件**：Json.NET — Newtonsoft.Json
- **上游项目**：https://github.com/JamesNK/Newtonsoft.Json ｜ https://www.nuget.org/packages/Newtonsoft.Json/
- **许可证**：The MIT License (MIT)
- **版权声明（原文）**：`Copyright (c) 2007 James Newton-King`
- **许可证全文**：见附录 A.1
- **使用方式**：以未修改的二进制 DLL 形式引用并随产品分发；未对二进制文件做任何修改。
- **义务**：随产品保留上述版权声明与许可声明（MIT 许可证条件）。

### 2.2 Microsoft.CodeAnalysis.dll

- **组件**：.NET Compiler Platform ("Roslyn") — 公共编译器与代码分析 API
- **上游项目**：https://github.com/dotnet/roslyn ｜ https://www.nuget.org/packages/Microsoft.CodeAnalysis.Common/
- **许可证**：Apache License, Version 2.0 (`Apache-2.0`)
- **版权归属**：Copyright (c) Microsoft Corporation；Copyright (c) .NET Foundation
- **许可证全文**：https://www.apache.org/licenses/LICENSE-2.0 （见附录 B）
- **使用方式**：以未修改的二进制 DLL 形式引用并随产品分发。
- **义务**：向接收方提供许可证副本；保留版权、专利、商标与归属声明；若上游发行包内含 `NOTICE` 文件，须一并保留其中归属声明（Apache-2.0
  第 4 条）。

> **许可证核对提示**：`dotnet/roslyn` 仓库的 `License.txt` 在 2020-01-23 的提交 "Use MIT license" 后为 **The MIT
License (MIT)**，版权为 `Copyright (c) .NET Foundation and Contributors`；而 .NET Foundation 项目登记与部分 NuGet 发行包另标注
> `Apache-2.0`。仓库声明与发行包标注口径可能随版本不同而不一致。
>
> 本表暂按 `Apache-2.0` 声明（履行 Apache 义务属更保守做法，不会减损权利）。 **发布前请核对随附 NuGet 包内的 `LICENSE` /
`THIRD-PARTY-NOTICES.txt` 与包的 license expression**：若确认为 `MIT`，请将本表及 2.2、2.3 的许可证改为 `MIT`，改按附录 A.2
> 的 MIT 条款履行（保留版权与许可声明），附录 B 的 Apache 义务不再适用；若确认为 `Apache-2.0`，则维持本声明。

### 2.3 Microsoft.CodeAnalysis.CSharp.dll

- **组件**：.NET Compiler Platform ("Roslyn") — C# 语言编译器与语法/语义 API
- **上游项目**：https://github.com/dotnet/roslyn ｜ https://www.nuget.org/packages/Microsoft.CodeAnalysis.CSharp/
- **许可证**：Apache License, Version 2.0 (`Apache-2.0`)
- **版权归属**：Copyright (c) Microsoft Corporation；Copyright (c) .NET Foundation
- **许可证全文**：https://www.apache.org/licenses/LICENSE-2.0 （见附录 B）
- **使用方式**：以未修改的二进制 DLL 形式引用并随产品分发。
- **义务**：同 2.2（含 2.2 的许可证核对提示）。

### 2.4 Mono.CSharp.dll

- **组件**：Mono C# Compiler（MCS / `Mono.CSharp` 命名空间，提供 `Evaluator` 等动态编译能力）
-

**上游项目**：https://github.com/mono/mono ｜ https://www.mono-project.com/ ｜ https://www.nuget.org/packages/Mono.CSharp/

- **许可证**：MIT License（Mono 仓库中的 `MIT.X11` 文本）
- **版权归属**：Mono Project 及其贡献者；源码文件头常见标注为 Novell, Inc. / Xamarin, Inc. / .NET Foundation 等，
  **请以实际随附版本对应的源码文件头为准**，不要以本文件替代原始版权声明。
- **许可证全文**：见附录 A.2
- **使用方式**：以未修改的二进制 DLL 形式引用并随产品分发。

> **版本核对提示（重要）**：Mono 仓库 `mcs/` 目录历史上存在多种许可证，其官方 `LICENSE` 明确写明 "Mono C# compiler: Dual
> licensed MIT X11 and GNU GPL"，而核心类库一直采用 MIT X11；自 2016-03-31 起，Mono 运行时与工具统一重新授权为 MIT。因此：
>
> - 若随附的是 **2016 年之后**的 Mono 版本，按 `MIT` 声明即可；
> - 若取自 **更早的版本**（例如部分 Unity / 旧版 NuGet 包中的 `Mono.CSharp.dll`，如 4.0.0.143），请核对该版本源码包内的
    `LICENSE`、`MIT.X11` 与 `LICENSE.GPL`，按 **MIT X11 / GNU GPL 双许可**评估所选许可对应的义务；
> - 无论何种版本，本产品均未修改其二进制文件。

### 2.5 Microsoft.CSharp.dll

- **组件**：`Microsoft.CSharp` 兼容程序集（提供 `Microsoft.CSharp.RuntimeBinder` 等，支撑 C# `dynamic` 动态绑定）
- **上游项目**：https://github.com/mono/mono （`mcs/class/` 类库）｜ https://www.mono-project.com/
- **许可证**：MIT License（Mono 仓库中的 `MIT.X11` 文本；Mono 官方 `LICENSE` 明确 "Class Libraries: All of the core classes
  licensed under the terms of the MIT X11 license"）
- **版权归属**：Mono Project 及其贡献者； **以实际随附版本对应的源码文件头为准**。
- **许可证全文**：见附录 A.2
- **使用方式**：以未修改的二进制 DLL 形式引用并随产品分发。

> **来源核对提示（重要，请勿跳过）**：`Microsoft.CSharp.dll` 这个文件名存在两种完全不同的来源，许可后果差别很大：
>
> 1. **Mono 实现的类库程序集**（本表所采用的判断）：随附版本 `4.6.57.0` 与 `Mono.CSharp.dll` 完全一致，符合 Mono
     同一套构建产物中类库程序集的版本特征；Mono 的 `mcs/class/` 类库树中提供 `Microsoft.CSharp`
     兼容实现（请以仓库实际目录与随附版本的源码包为准）。此情形下适用 **MIT X11**，与 2.4 同属 Mono 项目，按附录 A.2 履行即可。注意
     2.4 是编译器（历史上有双许可问题），本项是核心类库（一直为 MIT X11），二者许可路径并不相同。
> 2. **Microsoft .NET Framework / .NET 自带的 BCL 程序集**：微软原版 `Microsoft.CSharp.dll` 的程序集版本通常为 `4.0.0.0`
     ，由 .NET Framework 安装提供。若确认属于此情形，则它 **不是开源第三方组件**，本文件的 `MIT` 声明不适用，且单独附带分发运行时程序集须遵守
     Microsoft 的 .NET Framework 再分发条款，应改按对应许可单独处理。
>
> **发布前请核对**该文件的 `AssemblyCompany` / `AssemblyCopyright` / `AssemblyProduct` 属性、文件版本说明及其在项目中的来源路径（NuGet
> 包、`Mono` 安装目录，还是系统 GAC / 参考程序集目录），据此确认采用上述哪一种口径。无论何种情形，本产品均未修改其二进制文件。

---

## 3. 通用条款

1. **未修改声明**：本产品对上述五个 DLL 均仅做引用与再分发，未对二进制内容做任何修改；因此未产生 Apache-2.0 第 4 (b)
   条意义上"已修改文件"的标注义务。
2. **声明保留**：本文件及其中引用的版权声明、许可声明、许可证文本必须随包含上述 DLL 的产品副本一同提供，不得移除或更改。
3. **按"现状"提供**：上述第三方组件均按其各自许可证规定的 "AS IS" 条款提供，不含任何明示或默示担保；VYUHA
   不对其适用性、无侵权性或运行后果作出承诺。
4. **条款冲突**：如本文件的中文说明与英文许可证原文或上游官方声明不一致，以 **各上游项目发布的许可证原文及随附 NOTICE
   文件**为准；同名程序集的来源判定（见 2.5）以随附二进制的元数据与实际发行包为准。
5. **独立许可**：各组件相互独立，某一组件的许可状态不影响其他组件。
6. **咨询与索取**：有关本产品所含第三方组件的许可信息、源代码获取或合规问询，请联系：`2394579992@qq.com`。

---

## 附录 A — MIT License 全文

> 以下为 SPDX `MIT` 标准文本；Mono 仓库 `MIT.X11` 与之措辞一致，仍以随附版本源码包内原始文本为准。

### A.1 Newtonsoft.Json

```text
The MIT License (MIT)

Copyright (c) 2007 James Newton-King

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in
all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
THE SOFTWARE.
```

### A.2 Mono 组件（适用于 `Mono.CSharp.dll` 与 `Microsoft.CSharp.dll`）

```text
The MIT License (MIT / MIT X11)

Copyright (c) Mono Project contributors
(See the copyright headers of the source files shipped with your specific
version; typical attributions include Novell, Inc., Xamarin, Inc. and the
.NET Foundation.)

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in
all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
THE SOFTWARE.
```

> 若经 2.2 核对后确认 Roslyn 两个程序集按 `MIT` 授权，其许可证文本同样以本附录的 MIT 条款为准，版权行改为
> `Copyright (c) .NET Foundation and Contributors`（以随附包内声明为准）。

---

## 附录 B — Apache License, Version 2.0

适用于 `Microsoft.CodeAnalysis.dll` 与 `Microsoft.CodeAnalysis.CSharp.dll`（前提是 2.2 的核对结果确认为 `Apache-2.0`；若确认为
`MIT`，本附录不适用，改按附录 A.2 履行）。

- **官方全文（英文原文，具唯一权威性）**：https://www.apache.org/licenses/LICENSE-2.0
- **上游许可证文件**：https://github.com/dotnet/roslyn/blob/main/License.txt
- **上游第三方声明**：https://github.com/dotnet/roslyn/blob/main/THIRD-PARTY-NOTICES.txt

标准归属声明（boilerplate notice，原文）：

```text
Copyright (c) Microsoft Corporation
Copyright (c) .NET Foundation

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
```

> **分发提示**：Apache-2.0 第 4 (a) 条要求向接收方提供许可证副本。若产品需完全离线分发，请将官方 `LICENSE-2.0.txt`
> 全文另存为随产品分发的文件（例如 `THIRD-PARTY-LICENSES/LICENSE-2.0.txt`），并在本声明中给出相对路径；同时检查所用 NuGet
> 包内是否含 `NOTICE` 文件及其 `THIRD-PARTY-NOTICES.txt`，如有请一并保留。

---

*End of VYUHA Third Party Notice*
