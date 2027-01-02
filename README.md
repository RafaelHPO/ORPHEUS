# ORPHEUS

> **From sound to music.** — Transforme o que você ouve em música que você pode tocar.

**Status:** protótipo de interface com entrada de áudio local | **MVP:** Windows

## Protótipo de interface para Windows

O projeto C# em [`src/Orpheus.Desktop`](src/Orpheus.Desktop) abre a interface do Orpheus. É possível escolher ou arrastar um arquivo WAV/MP3, ver seu nome e tamanho e reproduzi-lo na própria janela. O arquivo é usado no local original, sem cópia ou envio. Transcrição, piano roll e tablatura ainda são indicações das próximas etapas. A interface ainda não chama o motor Python.

Para compilar com o SDK .NET 10:

```powershell
dotnet build src/Orpheus.Desktop/Orpheus.Desktop.csproj -c Release
```

Para publicar uma pasta executável para Windows x64:

```powershell
dotnet publish src/Orpheus.Desktop/Orpheus.Desktop.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:DebugType=None -o publicado/Orpheus
```

Abra `publicado/Orpheus/Orpheus.exe`. Distribua a pasta inteira, incluindo as bibliotecas geradas ao lado do executável.

## Visão do produto

ORPHEUS é um projeto de inteligência musical que pretende transformar áudio digital em partituras, tablaturas, cifras de acordes e visualizações de teclado, inclusive adaptando melodias entre instrumentos.

Imagine ouvir um piano em um vídeo do Instagram e querer tocar aquela melodia no violão. A proposta é capturar o áudio interno do dispositivo, selecionar o trecho e o instrumento de destino e receber uma representação musical editável, sem precisar saber o nome da música.

## Como funciona

```mermaid
flowchart TD
 A[Arquivo ou áudio interno] --> B[Processamento digital]
 B --> C[Separação instrumental opcional]
 C --> D[Transcrição automática]
 D --> E[MIDI e eventos musicais]
 E --> F[Motor de adaptação]
 F --> G[Partitura]
 F --> H[Tablatura]
 F --> I[Piano visual]
 F --> J[Cifras]
```

### Captura sem microfone

O sistema pretende acessar o fluxo digital de áudio disponibilizado pelo sistema operacional, evitando ruídos do ambiente.

| Plataforma | Tecnologia candidata | Restrição |
|---|---|---|
| Windows | WASAPI Loopback / NAudio | Conteúdo protegido |
| Android 10+ | AudioPlaybackCapture | Permissões e política do aplicativo de origem |
| Web | Captura de áudio da aba | Compatibilidade do navegador |
| iOS | ReplayKit | Restrições da plataforma |
| Arquivos | WAV, MP3, MP4 | Formatos suportados |

### Reconhecimento musical

Um afinador convencional identifica a frequência fundamental de uma nota. ORPHEUS pretende ir além, reconhecendo altura, início, duração, intensidade e notas simultâneas (transcrição polifônica). O Basic Pitch, do Spotify, é um candidato para converter áudio em MIDI sem treinar um modelo do zero.

### Tradução entre instrumentos

O MIDI representa notas e tempos independentemente do timbre original. Um motor de adaptação transforma esses eventos em uma execução possível no instrumento de destino.

Exemplo: piano E4, G4, A4, B4, C5 convertido em tablatura de violão:

```text
e|--0--3--5--7--8--|
B|-----------------|
G|-----------------|
D|-----------------|
A|-----------------|
E|-----------------|
```

Uma mesma nota pode ser executada em diferentes cordas e casas. O motor deverá considerar deslocamento da mão, abertura dos dedos, afinação e acordes simultâneos. Arranjos de piano com mais notas do que o violão comporta exigirão adaptação.

| Modo | Objetivo |
|---|---|
| Iniciante | Posições simples e cordas soltas |
| Intermediário | Equilíbrio entre fidelidade e facilidade |
| Avançado | Máxima fidelidade possível |

### Separação instrumental

Modelos como Demucs poderão auxiliar na separação de fontes em gravações com vários instrumentos. A capacidade de isolar piano ou violão depende do modelo e da qualidade do áudio.

## Funcionalidades planejadas

- Importação de áudio e vídeo.
- Captura de áudio interno quando permitida.
- Transcrição monofônica e polifônica.
- Conversão piano → violão, violão → piano e transcrição no instrumento original.
- Partituras, tablaturas, cifras e piano roll.
- Reprodução sincronizada, repetição e ajuste de velocidade.
- Edição manual e exportação MIDI/MusicXML.

## Tecnologias candidatas

| Camada | Tecnologia |
|---|---|
| Desktop e captura | .NET, NAudio |
| Processamento | Python |
| Transcrição | Basic Pitch |
| Separação | Demucs |
| Intercâmbio | MIDI, MusicXML |
| Notação | VexFlow, alphaTab |
| Web | React |
| Android | Kotlin |

O processamento local será priorizado quando viável, sem dependência obrigatória de APIs pagas.

## Roadmap

- [ ] **0.1** — Importar áudio isolado e gerar MIDI.
- [ ] **0.2** — Gerar partitura, tablatura e piano roll.
- [ ] **0.3** — Capturar áudio interno no Windows.
- [ ] **0.4** — Otimizar arranjos entre instrumentos.
- [ ] **0.5** — Investigar separação instrumental.
- [ ] **1.0** — Expandir para mobile e investigar transcrição quase em tempo real.

## Limitações

Ruído, harmônicos, reverberação e acordes densos podem gerar erros. MIDI não determina sozinho métrica, ritmo escrito ou digitação original. Captura depende das permissões do sistema e deve respeitar direitos autorais e proteção de conteúdo, sem contornar DRM.

## Referências

- [Basic Pitch](https://github.com/spotify/basic-pitch)
- [Demucs](https://github.com/facebookresearch/demucs)
- [NAudio](https://github.com/naudio/NAudio)
- [VexFlow](https://github.com/0xfe/vexflow)
- [alphaTab](https://github.com/CoderLine/alphaTab)

## Visão de futuro

Reduzir a distância entre ouvir e tocar: um tradutor musical entre áudio, notação e instrumentos.

Este repositório apresenta a proposta do produto. As funcionalidades ainda não foram implementadas. Licença a definir.
