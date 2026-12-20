# Deepwyn 0.1.0 · Visual Foundation

Da casa à gruta, o caminho segue para a direita pela margem do lago. A cena é contínua. O relógio dá uma volta em quatro minutos. O lugar muda com o vento, a luz e a chuva.

**Android ARM64 · Unity 6 · IL2CPP**
[Baixar o pacote com Deepwyn.apk](https://github.com/arthurkarger/Evergrove-unityport/actions/runs/50668506127/artifacts/17383209425) · [Build verificada](https://github.com/arthurkarger/Evergrove-unityport/actions/runs/50668506127) · [Código da versão compilada](https://github.com/arthurkarger/Deepwyn/commit/b6d8e2e07b7e3783b60f189fa61f0071550fc2d6)

O GitHub entrega um ZIP. Extraia Deepwyn.apk e abra o arquivo no Android. O artefato do Actions é temporário. Esta é uma versão de teste com assinatura de desenvolvimento. O pacote foi compilado e verificado, mas ainda precisa ser testado em aparelho físico.

![Casa ao entardecer, noite com chuva, lago ao amanhecer, floresta, entrada da gruta e cristais](Docs/Preview.png)

Capturas da prévia em Chromium. A versão Unity usa os mesmos desenhos e o mesmo mapa, com física, câmera e renderização próprias. As capturas nativas ainda precisam de validação.

## Abrir no Unity

1. Abra a raiz do repositório no Unity Hub com o Unity **6000.0.62f1**. Aguarde a instalação dos pacotes e a primeira importação.
2. O instalador configura URP 2D, materiais, atlas, normais, recortes do protagonista, Rule Tile, prefabs e configurações. Para repetir essa operação, use **Deepwyn → Prepare Valley**.
3. Abra **Assets/Deepwyn/Valley.unity** e pressione **Play**. O objeto Deepwyn instancia o cenário ao iniciar a partida. A janela Scene antes do Play mostra só o ponto de entrada.
4. Edite **Assets/Deepwyn/Setup/Foundation.asset** para ajustar o relógio, os gradientes, as curvas de vento e luz, a resolução, a chuva, a água e o movimento.

| Ação | Teclado | Tela sensível ao toque |
| --- | --- | --- |
| Andar | A / D | Arraste na metade esquerda |
| Correr | Segure Shift enquanto anda | Segure » enquanto anda |
| Saltar | Espaço, solte cedo para saltar menos | Segure ou solte ↑ |
| Avançar três horas | T | Botão de sol na prévia |
| Alternar chuva | R | Botão de chuva na prévia |
| Baixo, Médio, Alto, Ultra | 1, 2, 3, 4 | Perfil inicial Alto no Unity |

## Gerar executáveis

Instale o suporte à plataforma de destino pelo Unity Hub. Para Android, inclua SDK, NDK e OpenJDK. Os comandos do menu **Deepwyn → Build** usam a cena Valley. Para automação com o Editor licenciado, use um destes comandos, com UNITY apontando para o executável do Editor.

```sh
"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget Android -executeMethod Deepwyn.Editor.Install.Android -logFile -
"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget Win64 -executeMethod Deepwyn.Editor.Install.Windows -logFile -
"$UNITY" -batchmode -quit -projectPath "$PWD" -buildTarget Linux64 -executeMethod Deepwyn.Editor.Install.Linux -logFile -
```

As saídas ficam em **Builds/Android**, **Builds/Windows** ou **Builds/Linux**. Android usa ARM64 e IL2CPP. O pacote destina-se a testes locais. Não há chaves de publicação no projeto.

## Compilação pelo GitHub Actions

O [fluxo exclusivo do Deepwyn](https://github.com/arthurkarger/Evergrove-unityport/actions/workflows/build-deepwyn.yml) usa o ambiente de compilação do Evergrove-unityport. O código e os recursos do jogo ficam neste repositório. O campo `ref` da etapa de checkout fixa a revisão do Deepwyn. Uma nova execução manual recompila essa mesma revisão. Para compilar outras mudanças, atualize a revisão do checkout para o commit desejado. O fluxo verifica assinatura, identificador, arquivos do Unity e IL2CPP antes de disponibilizar o APK.

## Prévia independente

Este reprodutor em Canvas 2D roda offline no navegador. Ele usa os PNG, os OGG, o mapa e a tabela de animações do projeto. Simula o movimento sobre o perfil do terreno, o parallax, o ciclo de luz e os reflexos. As teclas de perfil ajustam a água, a vegetação e a quantidade de partículas. O navegador libera o áudio após uma tecla ou um toque. Para gerar o HTML, basta Node.js.

```sh
node Tools/Preview/pack.cjs
```

Abra **Builds/Deepwyn.html**. No celular, prefira a orientação horizontal. O botão ⛶ solicita tela cheia quando o navegador oferece esse recurso.

## Arquitetura

- **Valley.json** contém o traçado desenhado à mão, 101 elementos de composição, 12 luzes e a ordem das animações. A escala é de 16 pixels por unidade. O quadro de referência tem 512 × 288 pixels em 16:9.
- **Explorer** usa Rigidbody2D e cápsula com detecção contínua. A distância percorrida governa as pernas e os passos. **Controls** lê o teclado e os dedos separadamente pelo Input System.
- **Viewport** move a câmera virtual do Cinemachine. A câmera de mundo desenha uma vez na Render Texture. Uma câmera de composição lê esse quadro com filtragem Point. Glasswater reflete apenas a área do lago e das poças e desloca a amostragem em pixels inteiros.
- **ValleyScene** monta as camadas, o chão, o Tilemap em blocos, as fontes de luz e as sombras. A vegetação tem um shader de vento com máscara de altura e cor. A emissão de janelas e cristais usa um Shader Graph de sprite sem iluminação. O brilho combina halos locais com realce de regiões claras refletidas.
- **Atmosphere** controla emissores com limites de partículas e reutiliza objetos de respingo. **Soundscape** mistura nove gravações sintetizadas para o jogo.
- **Tools** contém as rotinas de rasterização, os quadros do protagonista, a síntese e a montagem da prévia. Os recursos já estão prontos em Resources. Para refazer os desenhos em Node, instale pngjs e execute Valley.cjs e Normals.cjs nessa ordem. Hearth.png e Windows.png são a arte-base e sua máscara de emissão. Sound.cjs requer FFmpeg.

A demonstração termina na gruta. Não há mineração, combate, loja, inventário, história ou geração de níveis.

Veja os [testes realizados e as pendências](Docs/Validation.md).
