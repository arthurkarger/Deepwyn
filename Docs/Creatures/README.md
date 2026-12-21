# 0.5.0 · Creatures of the Depths

![Golpe de espada contra o esqueleto trabalhador na mina](Strike.png)

Cada galeria abaixo abre uma imagem do Unity Player. A seleção usa a seed 2 e a câmera de exploração. Os personagens estão na mesma grade de 16 pixels por unidade. A lanterna do explorador permanece acesa nas duas vistas da câmara de cristais.

| Região | Encontros | Como reconhecer a preparação do ataque |
| --- | --- | --- |
| Rocha | [Slime cavernícola](Slime.png) e [morcego cavernícola](Bat.png) | O slime se comprime. O morcego solta o teto e abre as asas antes do mergulho. |
| Mina abandonada | [Mineiro corrompido](Miner.png) e [esqueleto trabalhador](Bones.png) | A picareta sobe acima da cabeça. A lâmina enferrujada recua por menos tempo. |
| Gruta úmida | [Sapo cavernícola](Toad.png) e [afogado](Drowned.png) | O sapo dobra as patas para saltar. O afogado puxa os braços antes de avançar. |
| Floresta de fungos | [Errante fúngico](Wanderer.png) e [guardião de fungos](Keeper.png) | O errante recua o ombro. O guardião ergue os dois braços e golpeia o chão. |
| Cristais | [Explorador cristalizado](Scout.png) e [golem cristalino](Golem.png) | O explorador investe rápido. O golem espera imóvel e arma um golpe mais lento e forte. |

### Câmara de cristais

| Lanterna | Lanterna e tocha |
| --- | --- |
| ![Golem sob a luz da lanterna](GolemLow.png) | ![Golem e tocha junto ao explorador](Golem.png) |

### Como os encontros funcionam

O mapa original determina as posições antes de aplicar o diário de escavação. A escolha considera bioma dominante, altura livre, distância entre encontros e comunicação com a entrada. O sapo tem preferência por poças e quedas de água. O morcego depende de um teto. Cada ponto verifica o apoio no terreno modificado antes da primeira ativação. O limite simultâneo varia de 5 a 8 criaturas conforme o perfil gráfico. São reutilizados oito corpos visuais, 24 partículas e oito canais de som.

A simulação consulta a matriz de colisão da mina. Cada ataque admite um contato durante os quadros ativos, com bloqueio de visão por rocha. O protagonista pode esquivar durante a recuperação da espada. A IA usa sondas locais para reconhecer degraus e bordas. Uma parede longa ou um poço profundo pode interromper a perseguição. Os inimigos não escavam.

O diário da expedição guarda a vida e o estado de cada encontro por espécie e célula de origem junto com os recursos no chão e na mochila. Ao carregar, sobreviventes voltam aos pontos de origem com a vida registrada. Posições intermediárias e fases dos golpes são transitórias. Salvamentos anteriores começam com 100 de vida. Para voltar a uma versão antiga do aplicativo, use um backup anterior à atualização.

### Verificações

- O modelo C# executou combates contra as dez espécies, incluindo defesa por esquiva, preparação, acerto único, reação ao dano, morte e proteção no retorno. A bateria de 150 seeds conferiu os cinco biomas, distâncias, determinismo e 520 passos de movimento por encontro com tempos de quadro variáveis. A remoção de teto e piso, o bloqueio por paredes e a reabertura do diário têm testes separados.
- O Unity Player 6000.0.62f1 executou os scripts atualizados numa cópia de teste com carregamento direto das folhas e dos sons. Um percurso automatizado posicionou o explorador perto dos encontros. As capturas usam os dois passes de câmera com saída de 768 × 576, antes da interface. A renderização por software usa a iluminação propagada e os halos do jogo com a limitação existente de luzes pontuais em llvmpipe.
- O duelo na mina usou o Input System. A esquiva evitou dano. Em outra sequência, o personagem morreu e reapareceu na entrada. Um combo derrotou o esqueleto e rendeu uma unidade de carvão. Após a escavação de um bloco na divisa de setores, o colisor adjacente continuou ativo. A releitura confirmou a tocha, a abertura, a durabilidade, o carvão e o encontro encerrado.
- Eventos de toque simulados acionaram espada, combo e esquiva. As verificações de interface cobriram cinco resoluções e teclado. Os testes anteriores de geração, mineração, inventário, luz e persistência passaram. O código de execução compilou com as definições de PC e Android. A checagem Android usou as bibliotecas gerenciadas do Player e uma declaração substituta para a vibração.
- Para repetir a galeria em um Player de teste com a definição `DEEPWYN_VISUAL_CHECK`, use o argumento `-dw-creatures`. O percurso usa dados temporários e grava imagens em **Frames**. Os nomes indicam o encontro, e a postura pode variar. As fotos com tochas e a de combate vêm das sessões adicionais.

A janela virtual não produziu capturas válidas da interface completa. A inspeção visual da interface final, a audição da mixagem, a importação em um Editor limpo, o empacotamento IL2CPP, a instalação do APK e a medição de desempenho no aparelho continuam pendentes.
