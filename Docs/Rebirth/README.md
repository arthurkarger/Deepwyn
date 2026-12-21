# Deepwyn 0.4.1 · Underground Rebirth

Capturas do Unity Player 6000.0.62f1. Cada imagem vem das câmeras do jogo, com a composição da água, a grade interna de 384 × 288 e saída de 768 × 576. O percurso usa a seed 2. A câmara de estudo é anterior à distribuição das novas cavernas.

## Estudo de escala

| Floresta | Câmara experimental |
| --- | --- |
| ![Floresta e reflexo do lago](Forest.png) | ![Primeira câmara, com raízes, vegetação, água e tocha](Prototype.png) |

A referência principal foi a arte de Valley.cjs e Pixels.cjs da revisão b6d8e2e. As raízes se dividem em traços progressivamente mais finos. O musgo usa pequenos grupos de luz sobre uma base contínua, como a folhagem da floresta. A rocha recebe os tons mais claros nas bordas expostas. As paredes distantes perdem contraste para separar os planos.

## Da floresta à rocha escavável

| Entrada de dia | Entrada à noite |
| --- | --- |
| ![Luz natural na entrada](Threshold.png) | ![Tochas na entrada à noite](Night.png) |
| **Contato entre a entrada e o terreno** | **Caverna rochosa** |
| ![Junção da arte fixa com o terreno minerável](Join.png) | ![Paredes sedimentares e raízes](Roots.png) |

## Galerias

| Minas abandonadas | Fenda de ligação |
| --- | --- |
| ![Galeria com carro e escoramento](Mine.png) | ![Desnível entre galerias](Fissure.png) |
| **Gruta úmida** | **Infiltração** |
| ![Água com nove apoios](Water.png) | ![Poça menor e goteira](Rill.png) |
| **Floresta de fungos** | **Caverna de cristais** |
| ![Duas colônias em níveis distintos](Grove.png) | ![Cristais em uma câmara profunda](Deep.png) |

[Outro afloramento de cristais](Lodes.png)

## Escavação na divisa de dois setores

| Antes | Depois |
| --- | --- |
| ![Tocha e apoios na galeria](Lantern.png) | ![Escavação após dois golpes](Excavated.png) |

O teste acionou o Input System na coluna 63 e atingiu a coluna 64, linha 19. O Physics2D confirmou a remoção da colisão só na célula escavada. O vagão e a viga perderam os apoios. Após gravar e reler o mapa e o diário num diretório de teste, a célula permaneceu aberta, com uma tocha posicionada e durabilidade de 478 em 480.

## Condições das capturas

Foi usada uma cópia isolada de um Player do próprio jogo, com o código atualizado recompilado, a cena e os materiais disponíveis nesse Player. Um carregador de teste importou em memória os PNG, mapas e recortes novos a 16 PPU, com filtro Point. O perfil foi inicializado por Foundation.Defaults. O roteiro posicionou o protagonista em pontos escolhidos e leu as câmeras após o desenho da cena, sem a interface de tela. Os pontos foram visitados separadamente.

A renderização OpenGL por software usou llvmpipe. Nessa configuração as luzes pontuais produziam retângulos pretos no subterrâneo. O jogo preserva os halos e o campo de luz nas paredes e desativa essas luzes locais nesse renderizador. A iluminação pontual de hardware continua habilitada no Android e nos demais renderizadores. A importação pelo Editor, o empacotamento do atlas, a iluminação na GPU do aparelho, o áudio e a taxa de quadros do APK ainda precisam de verificação.
