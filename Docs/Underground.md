# Underground Rebirth · validação

O fluxo manual **Deepwyn · APK Android** compila a revisão indicada em `ref` de `build-deepwyn.yml` no repositório Evergrove-unityport. O alvo é Android ARM64 com IL2CPP, pacote `com.arthurkarger.deepwyn`, versão 0.4.1 e código 7. O arquivo de saída é `Builds/Android/Deepwyn.apk`.

## Arte subterrânea

A partir da raiz, com Node 20+ e pngjs 7, execute em ordem `node Tools/Seams.cjs`, `node Tools/Verge.cjs`, `node Tools/Galleries.cjs` e `node Tools/Relics.cjs`. O último comando atualiza também as máscaras de apoio e espaço livre em `Regions.cs`. Os bits representam as colunas ocupadas pela união de todos os quadros, em torno do pivô. O jogo calcula os locais no mapa original e valida os apoios contra os blocos atuais após aplicar as alterações do save.

## Geração e persistência

O campo caveSeed do perfil Foundation aceita uma seed reproduzível ao criar um mundo. Com zero, a escolha ocorre uma única vez. A matriz de 15.360 bytes acompanha o diário e mantém o terreno original mesmo se uma futura versão mudar o algoritmo. Os arquivos Depths.txt e Depths035.txt continuam atendendo as partidas antigas.

Karst parte de camadas maciças e de um campo de densidade com distorção de coordenadas. Quatro níveis de drenagem com curvas, falhas, ramos laterais e câmaras formam a descida. As bacias dos cinco biomas mantêm as regiões de áudio e iluminação da versão anterior. O gerador refina as paredes, remove ilhas de rocha sem ligação com a borda e distribui veios. A busca por pontos de apoio verifica o caminho de ida e volta com folga para o corpo. É uma aproximação discreta do salto. O desenho das galerias varia dentro dessa estrutura.

As poças e os pequenos lagos são decorativos. Para um lago maior, nove células precisam formar uma margem nivelada. O reflexo usa a pose atual do protagonista. A remoção de um apoio invalida o lago e repinta as bordas locais.

## Validação desta revisão

[Capturas reais e condições de execução](Rebirth/)

- RebirthChecks passou em 300 seeds, incluindo valores negativos e extremos. Foram verificadas a ligação entre biomas, a continuidade da massa sólida, a presença dos sete recursos, os apoios, o espaço livre e as alterações após recarga. A validação automática do Editor usa um subconjunto de 12 seeds.
- Os testes dos mapas anteriores verificaram 154 e 143 posições decorativas. Também foram executados testes de leitura de um save anterior, mineração, mira, controles simulados de PC e toque, combate e diálogos.
- O código de execução compilou contra as bibliotecas gerenciadas do Player. O teste com a definição UNITY_ANDROID usou uma declaração auxiliar para Handheld.Vibrate. A verificação isolada de HLSL não cobre a compilação de variantes pelo Unity para o aparelho.
- Em .NET 8 otimizado no AMD EPYC 9V74, com aquecimento e seeds de 7901 a 8000, a mediana para gerar a matriz e validar as rotas foi de 4,03 ms. O percentil 95 foi de 11,92 ms. Para distribuir as decorações, os tempos foram de 1,31 ms e 4,13 ms. Essa medição de CPU não inclui o Unity, a criação de objetos, a gravação ou a renderização.

## Verificações reproduzíveis

- Execute `node Tools/CheckGeology.cjs` para conferir os recortes, os pontos de contato, a continuidade dos painéis, os mapas normais e a junção em x = 2104. A textura das bordas usa a mesma fase de 256 × 128 pixels da rocha contínua.
- O Editor chama `GeologyChecks.Run` com os dois mapas. O teste cobre as 256 vizinhanças em quatro setores, obstáculos, apoios parciais, pilares, propagação da luz e recarga após escavar. Os arquivos de teste são temporários.
- Na revisão visual, compare a entrada de dia e à noite. Caminhe nos dois sentidos pela costura e confira teto e piso durante um salto. Repita a inspeção com uma tocha, sem tocha, após cavar uma passagem e após remover os apoios de uma formação larga. A validação dos arquivos isolados não confirma o resultado no aparelho.


- Rode `node Tools/CheckSilence.cjs` e `node Tools/CheckTown.cjs` com pngjs 7. O primeiro verifica dimensões, conteúdo, variações entre quadros, paleta e altura em relação a Explorer.png. O segundo inspeciona a cidade e os interiores.
- Execute **Deepwyn → Prepare Valley** no Unity 6000.0.62f1. Depois de importar, **Deepwyn → Validate imports** também roda na preparação de cada build. O método verifica materiais, referências de áudio, nomes, recortes, 16 PPU, filtragem Point e ausência de mipmaps nas folhas.
- `SilenceChecks` simula o combo para ambos os lados com passos de 1/30, 1/60, 1/90 e 1/120 s. Verifica alcance, invulnerabilidade, intervalo entre esquivas, cancelamento, contato único por golpe, descida, recuperação, mineração, falas e pesos dos biomas. Essas simulações não medem FPS.
- `DepthChecks` verifica os dois desenhos de mina, oito direções de mira, durabilidade, pilhas, tochas, oclusão e persistência incremental. A validação do Editor também faz raycasts contra um Tilemap com CompositeCollider2D antes e depois de remover uma célula.

## Percurso de conferência em jogo

1. Entre em casa e na loja. Confira os comandos de saída e reposição. Teste a conversa de cada morador com e sem o minério relevante. Antero responde à quantidade de tochas.
2. Ao lado da forja, golpeie o boneco pela frente e de costas, perto e fora de alcance. Verifique uma reação por acerto, interrupção curta, retorno ao repouso e desvio para os dois lados. Confira o ataque descendente sobre o boneco. A reação a dano do protagonista só é exercitada por teste nesta versão.
3. Na mina, alterne ataque e picareta com um bloco parcialmente quebrado. O corte não deve gastar durabilidade, remover rocha ou conceder item. Mantenha um dedo na direção de movimento e use os botões com o outro.
4. Em um perfil de testes novo com seed 2, visite os pontos abaixo. As coordenadas são aproximadas e indicam coluna e linha do mapa da mina. A entrada está à esquerda e as linhas crescem para baixo. Verifique o áudio, as transições de luz, a oclusão e os apoios antes e depois de escavar.

| Região | Ponto de referência | O que conferir |
| --- | --- | --- |
| Rocha | 17, 16 | Luz da entrada, sedimentos e raízes |
| Mina abandonada | 63, 19 | Vagão, vigas, marcas de turno, correntes e madeira |
| Gruta úmida | 87, 42 | Goteiras, rocha molhada, água e reflexo local |
| Floresta de fungos | 127, 66 | Esporos, raízes e luz verde suave |
| Cristais | 95, 79 | Facetas violetas, minerais e reverberação longa |

5. Salve junto a uma tocha e um apoio removido, feche e abra. As estruturas decorativas usam os apoios do desenho original antes da aplicação do save. Um apoio perdido não deve reaparecer em outro piso. Os arquivos `Deepwyn-3.sav` e `Deepwyn-035.sav` mantêm os formatos anteriores.
6. No aparelho, confira a interface em paisagem, a legibilidade nos quatro perfis e o tempo por quadro com o Profiler. Valide instalação, execução e estabilidade em uma sessão real.
