# Underground Art Overhaul · validação

O fluxo manual **Deepwyn · APK Android** compila a revisão indicada em `ref` de `build-deepwyn.yml` no repositório Evergrove-unityport. O alvo é Android ARM64 com IL2CPP, pacote `com.arthurkarger.deepwyn`, versão 0.4.1 e código 6. O arquivo de saída é `Builds/Android/Deepwyn.apk`.

## Arte subterrânea

A partir da raiz, com Node 20+ e pngjs 7, execute em ordem `node Tools/Seams.cjs`, `node Tools/Galleries.cjs` e `node Tools/Relics.cjs`. O último comando atualiza também as máscaras de apoio e espaço livre em `Regions.cs`. Os bits representam as colunas ocupadas pela união de todos os quadros, em torno do pivô. O jogo calcula os locais no mapa original e valida os apoios contra os blocos atuais após aplicar as alterações do save.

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
4. Visite os pontos abaixo. As coordenadas são aproximadas e indicam coluna e linha do mapa da mina. A entrada está à esquerda e as linhas crescem para baixo. Verifique o áudio, as transições de luz, a oclusão e os apoios antes e depois de escavar.

| Região | Ponto de referência | O que conferir |
| --- | --- | --- |
| Rocha | 7, 8 | Luz da entrada, sedimentos e raízes |
| Mina abandonada | 62, 18 | Vagão, vigas, marcas de turno, correntes e madeira |
| Gruta úmida | 90, 38 | Goteiras, rocha molhada, água e reflexo local |
| Floresta de fungos | 36, 54 | Esporos, raízes e luz verde suave |
| Cristais | 76, 84 | Facetas violetas, minerais e reverberação longa |

5. Salve junto a uma tocha e um apoio removido, feche e abra. As estruturas decorativas usam os apoios do desenho original antes da aplicação do save. Um apoio perdido não deve reaparecer em outro piso. Os arquivos `Deepwyn-3.sav` e `Deepwyn-035.sav` mantêm os formatos anteriores.
6. No aparelho, confira a interface em paisagem, a legibilidade nos quatro perfis e o tempo por quadro com o Profiler. Valide instalação, execução e estabilidade em uma sessão real.
