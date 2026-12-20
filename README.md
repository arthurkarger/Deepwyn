# Deepwyn 0.3.0 · Into the Depths

[Build Android ARM64](https://github.com/arthurkarger/Evergrove-unityport/actions/runs/50697594537) · [Revisão do jogo](https://github.com/arthurkarger/Deepwyn/commit/6a8fbb6a63ebe19404871a5c5f400eefca3b08eb) · [Verificações](Docs/Validation.md)

O fluxo do Unity 6000.0.62f1 gera o artefato **Deepwyn-Android-ARM64** após uma compilação bem-sucedida. Extraia **Deepwyn.apk** do ZIP.

## Primeira expedição

Siga para a direita da casa dos pais. Cruze o portão e a ponte, passe pelo lago e pela floresta e continue além da antiga gruta de cristais. A área escavável começa depois da última tocha fixa. A mochila inicial contém a picareta da família e 30 tochas.

| Ação | PC | Android |
| --- | --- | --- |
| Mirar e minerar | Segure o botão esquerdo sobre uma rocha próxima | Selecione a picareta e mantenha o toque no bloco ou no botão da picareta |
| Fixar ou retirar tocha | Botão direito perto de um apoio ou sobre a tocha | Toque no botão de tocha ou selecione a tocha e toque no local |
| Escolher item | 1 a 5 | Toque na barra superior |
| Abrir mochila | Tab | Toque na bolsa |
| Trocar pilhas | Arraste com o mouse | Arraste com o dedo |
| Dividir | Selecione a pilha, escolha Dividir e toque no destino | Mesmo procedimento |

Para soltar uma pilha, confirme **Descartar**. Afaste-se antes de voltar para recolhê-la. A picareta quebrada permanece na mochila. Se ficar preso, use **Voltar à entrada** na mochila. Na cidade, entre na loja à esquerda da casa dos pais e use **Repor kit** para recuperar a picareta e completar as tochas até 30. Não há custos, receitas ou energia.

O jogo salva a cada 15 segundos, ao pausar e ao encerrar normalmente. **Deepwyn-3.sav** fica em Application.persistentDataPath. Cada registro contém posição, interior, itens, seleção, durabilidade, tochas, recursos soltos e setores de terreno alterados. A restauração ignora uma última gravação interrompida. O desenho fixo em **Depths.txt** usa 160 × 96 células em 60 setores. **Tools/Depths.cjs** é o desenho de autoria, **Stone.cjs** e **Explorer.cjs** geram os sprites e **DepthAudio.cjs** sintetiza os efeitos.

## Cidade e vale

A partida começa na porta da casa dos pais. À esquerda, procure a placa com uma espada sobre a vitrine da loja da família. A rua sobe até a praça do mercado, o poço, a igreja e o bairro dos artesãos. À direita, o portão leva à ponte de madeira e ao vale da versão 0.1.0, com a casa antiga, o lago, a floresta e a gruta.

![Casa dos pais, oficinas, praça, igreja, rua residencial e ponte ao anoitecer](Docs/Town.png)

Somente a casa dos pais e a loja de equipamentos têm interiores. Aproxime-se da porta no nível da rua e toque em **Entrar** ou pressione **E**. Dentro, use **Sair** ou **E** de qualquer ponto do cômodo. A transição devolve o protagonista à mesma porta. Os outros imóveis são cenográficos. A loja ainda não vende itens.

![A casa com as duas camas e a lareira, e a loja com o balcão e a bancada de ferramentas](Docs/Rooms.png)

As imagens acima são composições de conferência dos sprites nas posições do mapa. A luz e a água foram simuladas para comparar os horários. As capturas do jogo no aparelho ainda precisam ser verificadas.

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
| Entrar ou sair | E | Toque no botão central junto à porta ou dentro do cômodo |
| Avançar três horas | T | Ciclo automático de quatro minutos |
| Alternar chuva | R | Chuva automática |
| Baixo, Médio, Alto, Ultra | F1, F2, F3, F4 | Perfil inicial Alto no Unity |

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

## Mapa e recursos

- **Town.json** acrescenta 5.120 pixels à esquerda de **Valley.json**, na mesma escala de 16 pixels por unidade. A rua contém 12 casas distintas, a residência da família, seis comércios, a igreja, o mercado, a fonte, o poço, a ponte e dois portões com muralhas. Os pontos do terreno guiam o caminho, a colisão e a câmera.
- **Town.cs** agrupa as fachadas, objetos e vegetação em setores de 512 pixels. Cada setor é criado ao se aproximar e desativado ao sair da câmera com uma margem de segurança. A primeira visita carrega os sprites em memória. O exterior é ocultado durante a visita e apenas o interior em uso é instanciado. A troca ocorre sob a tela escurecida e preserva o horário e o clima.
- **Explorer** movimenta uma cápsula com Rigidbody2D. Uma folha adicional acompanha os 45 quadros originais com detalhes do cabelo, roupa, fivela e mochila. **Controls** usa teclado e multitoque pelo Input System.
- **Viewport** combina Cinemachine e Pixel Perfect Camera. A Render Texture recebe o mundo uma vez por quadro. **Glasswater** amostra a imagem refletida sobre o rio, o lago, as poças na rua e as águas da gruta. A chuva amplia as poças.
- **ValleyScene** gerencia o Tilemap em blocos, as luzes 2D, os materiais e as sombras. O orçamento de luzes locais no exterior é de 1, 3, 5 ou 7 para Baixo, Médio, Alto ou Ultra. Máscaras de janela independentes mantêm as fachadas legíveis. **Cloth** desloca o tecido das bandeiras e roupas conforme o vento.
- **Atmosphere** usa emissores com limites de partículas e reutiliza os respingos. **Soundscape** controla 18 faixas e efeitos originais. O balanço estéreo e o ganho variam com a distância horizontal. O som dos passos muda na ponte, nas ruas de pedra e dentro dos cômodos.

## Manutenção da arte

Os PNG, mapas e sons já estão prontos em **Assets/Deepwyn/Resources/Deepwyn**. A autoria fica em **Tools**. Com Node.js e pngjs 7, execute `node Tools/CheckTown.cjs` para conferir o mapa sem alterar os recursos.

A lista **family** em **Tools/Town.cjs** reúne a fachada, o interior e as posições da porta, janela, chaminé e ponto de chegada de cada imóvel da família. Para substituir uma fachada em uma futura reforma, mantenha o pivô no centro da base, use o mesmo nome com o sufixo **Glow** para a máscara e ajuste o deslocamento da porta em pixels. Registre a nova normal em **Tools/Normals.cjs**. Execute **Town.cjs**, **Normals.cjs** e **CheckTown.cjs** nessa ordem e reimporte a arte com **Deepwyn → Prepare Valley**.

**TownSound.cjs** sintetiza os nove efeitos da cidade com FFmpeg. As ferramentas da prévia antiga em **Tools/Preview** continuam disponíveis para a versão 0.1.0. O APK desta atualização usa o projeto Unity diretamente.
