# Deepwyn 0.6.0 · Light in the Darkness

## O ouro no fundo da galeria

| Antes de colocar a tocha | Depois de colocar a tocha |
| --- | --- |
| ![Galeria sem tocha](GoldBefore.png) | ![Veio de ouro à direita do explorador](GoldAfter.png) |
| ![Rachaduras durante a mineração](Fracture.png) | ![Cavidade depois de cinco golpes](Mined.png) |

A câmera permaneceu no mesmo ponto da seed 2. A primeira imagem é escura de propósito. O minério comum não emite luz. Do outro lado da parede, a chama só ilumina uma passagem quando uma abertura deixa a luz entrar.

## Outras capturas do Unity Player

| Material | Sem tocha | Com tocha |
| --- | --- | --- |
| Cobre | [Gruta](CopperBefore.png) | [Oxidação e reflexos](CopperAfter.png) |
| Ferro | [Galeria](IronBefore.png) | [Ferro e fungos](IronAfter.png) |
| Carvão | [Mina](CoalBefore.png) | [Fratura escura](CoalAfter.png) |
| Cristal | [Luz mineral](CrystalBefore.png) | [Duas temperaturas de luz](CrystalAfter.png) |

[Vale](Valley.png) · [Entrada](Threshold.png) · [Colocação por toque](Touch.png)

As capturas vieram das câmeras do Unity Player 6000.0.62f1 antes da interface. Para o teste, foi recompilado o código de jogo com o roteiro de verificação e um adaptador temporário de recursos para um Player anterior. O adaptador carregou os PNGs e as configurações atuais sem usar os dados antigos de Foundation. O renderizador de software OpenGL usa o caminho de compatibilidade do campo de luz. As imagens não avaliam os pontos de luz URP no aparelho, o empacotamento do atlas nem a multiplicação RGB do novo shader. O áudio ficou sem saída no ambiente de teste.

## Implementação

- **MineLighting** calcula a luz do céu por profundidade e exposição da entrada. As referências de dia são 35%, 15%, 7%, 2% e 0,5%. O contato com paredes e o bioma ajustam a contribuição local. As tochas alcançam até nove células. Raios diretos terminam na primeira face sólida. O retorno difuso percorre caminhos abertos com intensidade reduzida. A penumbra desenhada no corte da rocha não ilumina o ar do outro lado.
- **MineTerrain** usa um campo RGB de 34 × 34 amostras por setor de 16 × 16 blocos, incluindo bordas compartilhadas. A multiplicação ocorre em coordenadas do mundo depois do cenário, das criaturas e dos fragmentos, antes dos indicadores. A visibilidade do jogador só limita o que se vê. A luz continua vinculada às fontes. O orçamento de luzes pontuais considera o perfil gráfico e as lâmpadas já ativas na superfície.
- **Minerals.cjs** desenha os cinco materiais, as máscaras de reflexo, as rachaduras, os recursos soltos e os ícones. Os mapas de normais seguem os limites de cada quadro de personagem, evitando que uma pose altere a seguinte. O brilho discreto dos olhos fica restrito ao explorador cristalizado e ao golem, com linha de visão livre.
- O formato do save, os mapas antigos, a seed, os parâmetros da picareta e as regras de distribuição dos recursos foram mantidos.

## Verificação

Execute os scripts de verificação da pasta Tools com Node e pngjs. O comando `node Tools/CheckLight.cjs` verifica as normais, as junções dos veios, as facetas, a progressão das fraturas e os olhos. Para refazer esses recursos, use `node Tools/Minerals.cjs`.

No Unity, **Deepwyn → Validate imports** verifica as referências e chama **LightChecks.Run**. Os testes cobrem profundidade, luz mista, uma parede entre setores, escavação, queda da tocha, persistência e comparação entre atualização incremental e recálculo integral após várias edições.

Em um Player de verificação com `DEEPWYN_VISUAL_CHECK`, use `-dw-light` para o percurso de teclado e mouse ou `-dw-light-touch` para injetar eventos de toque. Os percursos usam um save temporário independente. O segundo verifica a seleção da tocha, a colocação junto aos pés e a mineração contínua onde a câmera atinge o limite inferior do mapa. Essas rotas não são compiladas no APK normal.

A validação em aparelho ainda deve cobrir Vulkan e OpenGL ES 3, sombras e normais em movimento, áudio, controles físicos, desempenho e reabertura do APK com um save existente.
