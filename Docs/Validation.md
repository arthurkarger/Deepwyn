# Verificação da versão 0.3.0

A [compilação Android](https://github.com/arthurkarger/Evergrove-unityport/actions/runs/50697594537) usa a revisão **6a8fbb6**. O estado e os logs ficam na execução do Actions.

- O compilador Roslyn verificou o C# de execução com módulos UnityEngine, Input System e Rule Tile, com substitutos locais para as interfaces do URP e Cinemachine.
- **DepthChecks** passou localmente nos testes de alcance e oito direções, sete tipos de recurso, limites de pilhas, troca e divisão, mochila cheia, quebra e reposição da picareta, apoio de tochas, propagação da luz e recarga incremental após gravação incompleta. A primeira falha de seleção diagonal foi corrigida.
- Os métodos de entrada do HUD e do controlador foram exercitados com teclado, mouse e multitoque simulados em cinco resoluções, incluindo troca de espaço, arraste, corrida ao minerar, posicionamento e abertura da mochila.
- **Deepwyn → Validate imports** inclui verificação dos recortes, áudio e colisão de Tilemap composta antes e depois da remoção de uma célula. Confira o resultado no log da Unity.
- Ainda é necessário jogar no PC e no Android, avaliar a sincronização visual do impacto no quinto quadro, verificar a movimentação dos itens, atravessar limites dos setores, retomar uma partida no dispositivo e medir o desempenho no Galaxy S24 Ultra. Nenhum resultado de FPS foi medido.

## Histórico

## Validação da versão 0.1.0

## APK nativo verificado

O [Unity 6000.0.62f1 compilou a revisão b6d8e2e](https://github.com/arthurkarger/Evergrove-unityport/actions/runs/50668506127) em 20/12/2026. A importação validou as 45 poses. O Editor compilou os scripts e os shaders do projeto para Android. O log incluiu avisos internos de truncamento de vetores no Light2D do URP. A aparência do resultado em Vulkan e OpenGL ES 3 precisa de validação no aparelho.

| Verificação | Resultado |
| --- | --- |
| Pacote | com.arthurkarger.deepwyn · 0.1.0 · versionCode 1 |
| Tamanho | 29.863.840 bytes |
| Assinatura | APK Signature Scheme v2 verificado |
| Arquitetura e runtime | arm64-v8a, libunity.so, libil2cpp.so, dados da cena e recursos do Deepwyn presentes |
| SHA-256 do APK | `98edddc195a39022ae7cd33b2ed6a9075486c06b659a001a939d27786d01afef` |

A cópia extraída do artefato foi conferida com o SHA-256 do APK registrado na build.

## Testes preliminares executados fora do Unity

| Verificação | Resultado |
| --- | --- |
| C# de execução | Roslyn compilou os scripts com módulos UnityEngine 6000.0.62, código do Input System 1.11.2 e Rule Tile 4.0.2. As interfaces de URP e Cinemachine foram simuladas localmente. O instalador do Editor depende do UnityEditor e não fez parte desse teste. |
| HLSL | Oito estágios de vértice e fragmento em Dawn, Sway, Glasswater e Motes passaram por glslang para SPIR-V com definições substitutas para as macros Unity. O teste cobre a sintaxe dos programas isolados. |
| Prévia Chromium | Percurso de ida e volta aos dois limites, corrida, mudança de direção, salto curto e longo, aterrissagem, contato com as rampas e ativação das sete animações. |
| Toque simulado | Analógico, corrida e salto simultâneos em uma janela de 915 × 412. Retorno ao repouso ao levantar os dedos. |
| Água e atmosfera | Verificação de mudança da imagem do reflexo ao longo do tempo, chuva, avanço do horário e inspeção de seis quadros da prévia. |
| Sons | Nove arquivos Vorbis originais. A mixagem final em alto-falantes de celular ainda requer avaliação. |

Para repetir o teste da prévia com Node e Playwright instalado, execute os comandos abaixo. CHROMIUM pode apontar para uma instalação local do navegador.

```sh
node Tools/Preview/pack.cjs
node Tools/Preview/test.cjs Builds/Deepwyn.html Builds/Captures
```

## Avaliação visual

As [imagens da prévia](Preview.png) registram a casa ao entardecer e à noite, o campo ao amanhecer, a floresta com chuva, a entrada e o interior da gruta. A comparação foi feita com capturas de [Kingdom Two Crowns](https://kingdomthegame.com/kingdom-two-crowns/), [galeria Steam](https://steamcommunity.com/app/701160/screenshots/) e [Norse Lands](https://hot.game/ru-ru/game/Kingdom-Two-Crowns-Norse-Lands-Edition). A pesquisa identificou o [vídeo de gameplay da Raw Fury](https://www.youtube.com/watch?v=mVRQNRz8ERU). Não houve análise quadro a quadro do vídeo nem incorporação de conteúdo do jogo de referência.

O protagonista em repouso ocupa cerca de 29 dos 288 pixels verticais. A margem fica aproximadamente a dois terços da tela. A água reflete a faixa visível acima dela. O primeiro teste tinha árvores cobrindo parte do horizonte, uma linha horizontal no fundo da gruta e ondulação forte perto dos pés. A revisão abriu a vista entre as copas, recompôs o fundo rochoso, escureceu as pedras da margem e reduziu o deslocamento perto da linha de água.

A arte ainda difere da referência. Os troncos têm recortes mais angulosos, a folhagem se concentra em grupos mais nítidos e a cena usa uma casa isolada. O personagem a pé, os cristais e o cenário são originais. A névoa e o balanço das árvores são aproximações. A prévia usa iluminação por composição em Canvas. Materiais, sombras e cores finais da URP precisam ser comparados em capturas nativas.

## Testes nativos pendentes

1. Rode **Deepwyn → Validate imports** e confira a cena no Play Mode. Verifique no Console a importação das 45 poses, dos materiais, do Shader Graph, dos sons e das referências.
2. Com o jogo rodando, use **Deepwyn → QA → Walk and capture (Play Mode)** sem pressionar as teclas. O teste envia eventos ao Input System, verifica deslocamento, corrida, salto, aterrissagem e piso, e grava seis quadros em **Builds/QA**. Os registros pontuais do ProfilerRecorder servem para diagnóstico inicial.
3. Em builds de desenvolvimento, confira o Profiler no Android e no PC. Meça CPU, GPU, GC, memória de texturas, luzes e overdraw durante a travessia com chuva e na gruta. Repita os quatro perfis. A meta de 60 FPS no Galaxy S24 Ultra em Alto requer manter aproximadamente 16,67 ms por quadro em uso sustentado.
4. Verifique Vulkan e OpenGL ES 3 em aparelho físico, a orientação horizontal, a área segura, os três toques, o áudio e a recuperação após minimizar. Teste no PC com taxas de atualização e proporções distintas.

A compilação Android foi concluída no GitHub Actions. Ainda faltam a execução em aparelho, o Profiler e as builds de PC. Não há resultado medido de FPS.
