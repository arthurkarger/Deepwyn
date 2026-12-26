# The Merchant’s Legacy · 0.8.0

![Loja da família na rua da vila](Legacy.png)

## A primeira venda

A loja fica à esquerda da casa dos pais, antes da ferraria. Entre e caminhe para a esquerda até o balcão. Use **E** ou toque em **Balcão**. Para experimentar sem descer à mina, anuncie uma madeira do pacote inicial.

1. Em **Mochila**, selecione o produto. As pilhas do mesmo item aparecem juntas.
2. Escolha quantas unidades oferecer com **−**, **+** ou **Tudo**. Toque em **Preço un.** para digitar o valor. Confirme em **Aplicar** e **Anunciar**.
3. Use **À venda** para revisar os anúncios. O número verde mostra quantidade e preço por unidade. **Retirar** desfaz um anúncio sem mexer no inventário.
4. Abra a loja. Em condições normais, cada nova visita leva de 10 a 30 segundos. Deixe livre a cortina à direita. O ícone acima do cliente indica o pedido.
5. Volte ao balcão e use **Atender** ou **E**. A compra só acontece quando você confirma em **Vender** e o cliente aceita. Um preço alto pode gerar uma contraproposta. Use **Alterar preço** e **Proposta** para avaliar o novo valor e confirme separadamente. Esse desconto vale só para a venda atual.
6. **Balcão** volta à gestão mesmo durante o atendimento. **Fechar loja** mostra o resumo do turno. **Histórico** guarda os 12 últimos recibos e os totais acumulados. Para sair do prédio, afaste-se do balcão e use **Sair**.

![Entrada pela cortina](Vestibule.png)

## Circulação e preços

Cada cliente tem um nome e um dos seis perfis. As preferências aumentam a chance de escolher determinados produtos. A disponibilidade, o valor e a raridade também influenciam o pedido. O comprador aceita preços baixos ou justos. Insistir num preço excessivo pode encerrar a conversa sem venda.

A fila comporta três pessoas. Só o primeiro cliente escolhe um produto, sempre do estoque anunciado naquele instante. Enquanto você lê o menu a paciência fica pausada. Quando o jogador sai do prédio, a fila é desfeita. Um turno deixado aberto continua ao voltar, com novos clientes. Carregar uma partida também recomeça a fila sem repetir pedidos.

![Fila no corredor livre até o balcão](Customers.png)

O saldo aparece na mochila. A espada e a picareta herdadas, peças vestidas, ferramentas em uso e tochas gratuitas ficam protegidas. A loja mantém a reposição gratuita original. Fabricar tochas simples libera a quantidade correspondente para venda. Em partidas anteriores, apenas o excedente das oito iniciais recebe esse crédito. Retirar uma tocha da parede ou do chão não cria novo crédito.

| Produto | Moedas de Ouro por unidade |
| --- | ---: |
| Madeira | 2 |
| Pedra | 1 |
| Carvão | 4 |
| Cobre / Ferro | 8 / 15 |
| Lingote de cobre / ferro / aço | 20 / 35 / 60 |
| Espada de cobre / ferro / aço / mithril | 120 / 220 / 400 / 850 |

A moeda fica disponível para o progresso futuro. Nesta versão, o jogador acumula o saldo. A ferraria continua aceitando materiais.

![Pagamento e entrega da mercadoria](Sold.png)
![Saída pela porta original](Departure.png)

## Código e validação

- [Ledger](../../Assets/Deepwyn/Runtime/Ledger.cs) calcula o valor comercial no catálogo da ferraria, reserva produtos por identificador e confirma estoque, saldo e recibos na mesma gravação. [ExpeditionSave](../../Assets/Deepwyn/Runtime/ExpeditionSave.cs) usa o registro opcional 253. Guarde uma cópia do diário e do mundo antes de atualizar.
- [Customers](../../Assets/Deepwyn/Runtime/Customers.cs), [Storefront](../../Assets/Deepwyn/Runtime/Storefront.cs) e [TradeHud](../../Assets/Deepwyn/Runtime/TradeHud.cs) controlam os perfis, a circulação e o atendimento. Os intervalos são ajustáveis em Foundation. Três personagens e seus renderizadores são reutilizados por visita à loja.
- Rode `node Tools/Merchants.cjs` e `node Tools/Till.cjs` para reexportar arte e efeito de moedas. Verifique os 180 quadros e os contatos com o chão com `node Tools/CheckMerchant.cjs`. O projeto usa 16 pixels por unidade, atlas e filtro Point.
- [MerchantChecks](../../Assets/Deepwyn/Editor/MerchantChecks.cs) integra a validação do Editor. Testa filas, falta de estoque, negociação, fechamento, bloqueio de duplicações e gravações interrompidas. Os percursos opcionais `-dw-market` e `-dw-market-touch` usam a configuração DEEPWYN_VISUAL_CHECK com saves separados. O teste acelera o intervalo dos clientes e fornece 12 cobres para repetir a operação.
- As capturas mostram o mundo no Unity Player 6000.0.62f1 usando código e recursos da 0.8 em um player de teste preexistente. O renderizador local por software desativa luzes pontuais da URP. A captura da câmera ocorre antes da interface. A leitura dos menus, o áudio no aparelho, a iluminação final e a taxa de quadros precisam de conferência num dispositivo físico.
