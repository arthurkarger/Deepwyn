# Steel & Stone · 0.7.0

![Ferraria em frente ao lago](Foundry.png)

## De volta à vila

Bento trabalha na ferraria ao lado do boneco de treino, à esquerda da loja da família. Entre e fale com ele junto à bigorna. A oficina aceita materiais em lotes. Se faltar espaço para a produção inteira, a bolsa permanece intacta. As receitas estão disponíveis desde o início e exigem o local e os ingredientes corretos. O serviço não cobra moedas.

![Bento junto à bigorna](Bento.png)

| Local | O que produzir |
| --- | --- |
| Mochila · 7 receitas | Tochas, cordas, flechas, madeira preparada, argila, unguento e componentes |
| Ferraria · 63 receitas | Tecido, couro tratado, óleo, seis tipos de lingotes, armas, ferramentas, armaduras, acessórios, tochas reforçadas e lanternas |

**Madeira** vem de galhos junto às árvores e de suprimentos nas minas. Aproxime-se e use o comando de interação. A coleta preserva a árvore. Os pontos renováveis usam 150 segundos de exploração ativa. Salvar e recarregar não reinicia a contagem. Os achados nas minas são finitos e dependem da rocha de apoio.

![Suprimentos na galeria sob luz portátil](Cache.png)

## Equipamentos

Há 92 itens além dos códigos reservados para vazio e limite de terreno. A espada da família e a picareta antiga acompanham o protagonista desde a primeira partida. Para fabricar equipamentos, procure cobre, ferro, aço e mithril, nessa ordem. Prata e ouro são úteis para acessórios. Terra e pedra compartilham a ação de escavação da picareta.

| Família | Dano base do primeiro ao quarto modelo | Uso |
| --- | --- | --- |
| Espada | 3 / 5 / 7 / 10 | Combos de três golpes |
| Adaga | 2 / 3 / 5 / 7 | Recuperação curta e crítico frequente |
| Machado | 4 / 7 / 10 / 15 | Varredura pesada |
| Lança | 3 / 4 / 6 / 9 | Estocada de longo alcance |
| Arco | 2 / 4 / 6 / 8 | Carregamento, flechas e trajetória balística |

Os valores consideram a escala atual de 3 a 16 pontos de vida das criaturas. A espada herdada tem 2 pontos de dano base.

![Lança em uso](Swing3.png)
![Arco em uso](Swing4.png)

Cada conjunto inclui elmo, peitoral, calças e botas. Couro, cobre, ferro, aço e mithril dão respectivamente 4, 8, 14, 22 e 30 pontos de defesa somando as peças, antes dos bônus. Dois espaços de acessórios e um de lanterna complementam o traje. Tochas simples e reforçadas ficam presas à rocha. As três lanternas acompanham o explorador.

![Traje equipado no exterior da ferraria](Suit2.png)

## Implementação e verificação

- Os arquivos de jogo ficam em [Runtime](../../Assets/Deepwyn/Runtime/). Smithing define itens e receitas. Outfit trata da bolsa e de atributos. Wardrobe acompanha as poses do protagonista. SmithHud e SatchelHud mostram a oficina, as receitas e o traje.
- Gathering e Forage controlam a coleta. Os veios adicionais ocupam pedra intacta por seed. ExpeditionSave conserva os 20 espaços originais e lê uma extensão do diário para o restante da bolsa, equipamento, tochas reforçadas e coleta. Faça backup do diário junto ao arquivo de mundo antes de trocar de versão.
- A partir da raiz, rode `node Tools/Explorer.cjs --steel`, `node Tools/Foundry.cjs`, `node Tools/Minerals.cjs` e `node Tools/Anvil.cjs` para reexportar as folhas e efeitos. Reaplique Foundry depois de exportar a cidade. Execute `node Tools/CheckSteel.cjs` para conferir a arte. O comando de validação do Editor inclui [SteelChecks](../../Assets/Deepwyn/Editor/SteelChecks.cs).
- Os testes de lógica incluem fabricação individual e em lote, falta de materiais, bolsa cheia, armas, conjuntos, ferramentas, coleta, iluminação portátil, 32 seeds e leitura de um registro binário de teste da 0.6.
- As imagens desta página vêm da câmera do mundo em um Unity Player 6000.0.62f1 preexistente com o código e recursos da 0.7 carregados por um adaptador de teste. A renderização local por software omitiu as luzes pontuais da URP e a captura não inclui a interface. Os percursos automatizados usaram teclado, mouse e toque simulado. O acabamento da interface, o áudio, a iluminação nativa e o desempenho precisam de conferência em aparelho físico.
