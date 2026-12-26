using UnityEngine;

namespace Deepwyn
{
    public sealed partial class SatchelHud
    {
        enum Market { Closed,Stock,Order,Keypad,Report,History }
        Market market,back;
        Ledger Till=>bag.Shop;
        ShopFloor Store=>world.Customers;
        readonly Texture2D bookCover=Resources.Load<Texture2D>(Art+"MBook"),coin=Resources.Load<Texture2D>(Art+"MGold"),
            faces=Resources.Load<Texture2D>(Art+"MGuests");
        readonly int[] products=new int[Smithing.Count];
        readonly string[] stockLabels=new string[Smithing.Count],receipts=new string[Ledger.HistorySize];
        static readonly string[] digits={"1","2","3","4","5","6","7","8","9","Apagar","0","Limpar"};
        static readonly Color sage=new(.63f,.87f,.62f),wine=new(1,.56f,.42f);
        int items,first,product,quantity,unitPrice,token,historyAt,buffer,version=-1,stamp=-1;
        bool listedOnly;
        string stockText,quantityText,unitText,reference,orderText,orderTotal,welcome,reply,nameLabel,
            offerPage,session,sessionValue,bestseller,inputText,report,reportTotals,historyPage,lifetime;
        string purse;
        long lastGold=-1;
        Rect ProductLine(int i)=>Panel(8,42+17*i,110,16);
        Rect Control(int i)=>Panel(122+38*i,69,36,16);
        Rect Pad(int i)=>Panel(102+44*(i%3),41+21*(i/3),41,19);
        Rect Change=>Panel(122,87,112,18);
        Rect Apply=>Panel(122,108,68,18);
        Rect Erase=>Panel(192,108,42,18);
        Rect Sell=>Panel(9,133,69,19);
        Rect Haggle=>Panel(81,133,82,19);
        Rect Refuse=>Panel(166,133,69,19);
        Rect BackShelf=>Panel(9,6,53,15);
        Rect BookTab=>Panel(65,6,51,15);
        Rect Prev=>Panel(8,133,20,18);
        Rect NextPage=>Panel(61,133,20,18);
        Rect Service=>Panel(83,133,60,18);
        Rect Shutter=>Panel(145,133,90,18);
        void Balance(float x,float y,float width){
            if(lastGold!=Till.Gold){lastGold=Till.Gold;purse=lastGold.ToString("N0");}
            GUI.DrawTexture(Panel(x,y+1,12,12),coin);
            Text(Panel(x+13,y,width-13,14),purse,Mathf.Min(7.4f,(width-13)*1.6f/Mathf.Max(1,purse.Length))*unit,gold,TextAnchor.MiddleLeft);
        }
        public void Counter(){
            if(world.Room!=1||!Store.Present)return;
            if(!Open)Toggle();
            noticeTime=0;
            first=historyAt=0;listedOnly=false;product=0;
            if(Store.Request!=null)Order();else Shelf();
        }
        void Shelf(){
            market=Market.Stock;
            RefreshStock();
        }
        void PickProduct(int id){
            product=id;int n=Till.Available(id);
            quantity=Till.Stock(id)>0?Till.Stock(id):Mathf.Min(1,n);
            unitPrice=id==0?0:Till.Price(id);
            Fields();
        }
        void Fields(){
            quantityText="Quantidade   "+quantity+" / "+Till.Available(product);
            unitText="Preço un.   "+unitPrice;
            reference="Valor base   "+ItemInfo.All[product].Value;
        }
        void RefreshStock(){
            Till.Sync();version=Till.Revision;stamp=-1;items=0;
            // One line per identifier, even when a stack is split across pages.
            for(int i=1;i<Smithing.Count;i++){
                int n=Till.Available(i);
                if(n==0||listedOnly&&Till.Stock(i)==0)continue;
                products[items++]=i;
                stockLabels[i]=Till.Stock(i)>0?Till.Stock(i)+" × "+Till.Price(i):"× "+n;
            }
            if(first>=items)first=items>0?((items-1)/5)*5:0;
            offerPage=(first/5+1)+" / "+Mathf.Max(1,(items+4)/5);
            bool found=false;
            for(int i=first;i<Mathf.Min(first+5,items);i++)found|=products[i]==product;
            PickProduct(found?product:first<items?products[first]:0);
            Session();
        }
        void Session(){
            int key=Store.Request?.Ticket??0;
            if(key==stamp&&version==Till.Revision)return;
            stamp=key;version=Till.Revision;
            session=Till.Served+" atendidos   ·   "+Till.Sales+" vendas";
            sessionValue="Receita   "+Till.Revenue;
            stockText="À venda   "+Till.Lines;
        }
        void Order(){
            var c=Store.Request;
            if(c==null){Shelf();return;}
            market=Market.Order;token=c.Ticket;product=c.Product;quantity=c.Quantity;
            unitPrice=Till.Price(product);
            welcome=c.Greeting();nameLabel=Shopper.Names[c.Look]+"  ·  "+Shopper.Jobs[c.Role];
            Quote();
        }
        void Quote(){
            var c=Store.Request;
            if(c==null||c.Ticket!=token){Shelf();return;}
            version=Till.Revision;
            orderText="Pedido   "+quantity+"     ·     À venda   "+Till.Stock(product);
            orderTotal=quantity+" × "+unitPrice+"   =   "+quantity*unitPrice;
            reply=c.Reaction(unitPrice);
        }
        void ChangePrice(){
            back=market;market=Market.Keypad;buffer=0;inputText="—";
        }
        void Keypad(Vector2 p){
            for(int i=0;i<12;i++)if(Pad(i).Contains(p)){
                if(i==9)buffer/=10;
                else if(i==11)buffer=0;
                else if(buffer<=9999)buffer=buffer*10+(i==10?0:i+1);
                inputText=buffer==0?"—":buffer.ToString();return;
            }
            if(Panel(9,98,85,22).Contains(p)){
                buffer=ItemInfo.All[product].Value;inputText=buffer.ToString();
            }
            if(Sell.Contains(p)){market=back;return;}
            if(Haggle.Contains(p)&&back==Market.Order&&Store.Request?.RefusedPrice>0){
                buffer=Store.Request.Limit;inputText=buffer.ToString();
            }
            if(Refuse.Contains(p)&&buffer>0){unitPrice=buffer;market=back;if(back==Market.Order)Quote();else Fields();}
        }
        void Serve(Vector2 p){
            var c=Store.Request;
            if(c==null||c.Ticket!=token){Shelf();return;}
            if(Haggle.Contains(p)){ChangePrice();return;}
            if(Refuse.Contains(p)){
                if(Store.Reject(token)){game.Flush();game.Sound("shift");}
                Toggle();return;
            }
            if(!Sell.Contains(p))return;
            Deal result=Store.Confirm(token,unitPrice,game.Store);
            if(result==Deal.Counter){Quote();game.Sound("shift");return;}
            if(result==Deal.SaveFailed){Message("Falha ao salvar. Venda desfeita.");return;}
            Toggle();
            if(result==Deal.Sold){game.Sound("coins");Message("+"+quantity*unitPrice+"  ·  Moeda de Ouro");}
            else if(result==Deal.Rejected){game.Flush();Message("Vou deixar para outra vez.");}
            else Message("Este pedido não está mais disponível.");
        }
        void History(){
            market=Market.History;
            historyAt=Mathf.Clamp(historyAt,0,Mathf.Max(0,(Till.HistoryCount-1)/4*4));
            historyPage=(historyAt/4+1)+" / "+Mathf.Max(1,(Till.HistoryCount+3)/4);
            lifetime=Till.LifetimeSales+" vendas   ·   "+Till.LifetimeUnits+" itens   ·   "+Till.LifetimeDeclines+" recusas";
            for(int i=0;i<Till.HistoryCount;i++){
                var r=Till.History(i);
                receipts[i]=r.Units+" × "+r.Price+"   ·   +"+r.Total;
            }
        }
        void Report(){
            Store.Close();game.Flush();market=Market.Report;
            report=Till.Served+" atendidos     ·     "+Till.Sales+" vendas     ·     "+Till.Declines+" recusas";
            reportTotals=Till.Units+" itens vendidos     ·     "+Till.Revenue+" moedas recebidas";
            bestseller=Till.Best>0?ItemInfo.All[Till.Best].Name:"Ainda não houve vendas";
        }
        void TradeTouch(Vector2 p){
            if(market==Market.Keypad){Keypad(p);return;}
            if(BackShelf.Contains(p)){Shelf();return;}
            if(BookTab.Contains(p)){History();return;}
            if(market==Market.Order){Serve(p);return;}
            if(market==Market.Report){if(Haggle.Contains(p))Toggle();return;}
            if(market==Market.History){
                if(Prev.Contains(p)){historyAt-=4;History();}
                if(NextPage.Contains(p)){historyAt+=4;History();}
                return;
            }
            if(Service.Contains(p)&&Store.Request!=null){Order();return;}
            if(Shutter.Contains(p)){
                if(Till.Open){Report();return;}
                if(!Store.Open()){Message(Store.Count>0?"Aguarde a saída dos clientes.":"Anuncie um produto primeiro.");return;}
                game.Flush();Toggle();Message("Loja aberta. Aguarde junto ao balcão.");return;
            }
            if(Panel(8,24,110,17).Contains(p)){
                listedOnly=Panel(62,24,56,17).Contains(p);first=0;RefreshStock();return;
            }
            if(Prev.Contains(p)||NextPage.Contains(p)){
                if(Prev.Contains(p))first=Mathf.Max(0,first-5);
                else if(first+5<items)first+=5;
                RefreshStock();return;
            }
            for(int i=0;i<5&&first+i<items;i++)if(ProductLine(i).Contains(p)){PickProduct(products[first+i]);return;}
            if(product==0)return;
            int n=Till.Available(product);
            if(Control(0).Contains(p))quantity=Mathf.Max(1,quantity-1);
            if(Control(1).Contains(p))quantity=Mathf.Min(n,quantity+1);
            if(Control(2).Contains(p))quantity=n;
            if(Change.Contains(p)){ChangePrice();return;}
            bool remove=Erase.Contains(p);
            if(Apply.Contains(p)||remove&&Till.Stock(product)>0){
                if(Till.Offer(product,remove?0:quantity,remove?Till.Price(product):unitPrice)){
                    game.Sound("shift");game.Flush();RefreshStock();
                }
                return;
            }
            Fields();
        }
        void Caption(float x,float y,float w,float h,string s,float size,Color color,TextAnchor a=TextAnchor.MiddleCenter){
            Text(Panel(x,y,w,h),s,size*unit,color,a,true);
        }
        void DrawShelf(){
            if(version!=Till.Revision)RefreshStock();else Session();
            Button(Panel(8,25,53,15),"Mochila",!listedOnly);
            Button(Panel(63,25,55,15),stockText,listedOnly);
            for(int k=0;k<5&&first+k<items;k++){
                int id=products[first+k];Rect b=ProductLine(k);bool selling=Till.Stock(id)>0;
                GUI.color=product==id?new Color(.36f,.23f,.18f):new Color(.19f,.13f,.17f);
                GUI.DrawTexture(b,Texture2D.whiteTexture);
                GUI.color=Color.white;
                ArtIcon(Panel(9,42+17*k,16,16),id);
                Caption(26,42+17*k,61,16,ItemInfo.All[id].Name,6.25f,product==id?gold:paper,TextAnchor.MiddleLeft);
                Caption(87,42+17*k,30,16,stockLabels[id],5.9f,selling?sage:paper,TextAnchor.MiddleRight);
            }
            if(items==0)Caption(11,48,102,64,listedOnly?"Nenhum anúncio.\nToque em Mochila.":"Nenhum produto livre.\nO kit inicial fica reservado.",7,paper);
            Caption(122,24,112,11,session,6.4f,paper);
            Caption(122,35,112,10,sessionValue,6.5f,gold);
            if(product!=0){
                Caption(122,46,112,11,reference,6.5f,paper);
                Caption(122,57,112,11,quantityText,7.25f,gold);
                Button(Control(0),"−");Button(Control(1),"+");Button(Control(2),"Tudo");
                Button(Change,unitText);Button(Apply,Till.Stock(product)>0?"Atualizar":"Anunciar");
                Button(Erase,"Retirar",Till.Stock(product)>0);
            }
            Button(Prev,"<");Button(NextPage,">");Caption(28,133,33,18,offerPage,6.5f,paper);
            Button(Service,"Atender",Store.Request!=null);Button(Shutter,Till.Open?"Fechar loja":"Abrir loja");
        }
        void DrawOrder(){
            var c=Store.Request;
            if(c==null||c.Ticket!=token){Shelf();return;}
            if(version!=Till.Revision)Quote();
            GUI.DrawTextureWithTexCoords(Panel(12,24,39,44),faces,new Rect(8/15f,1-(c.Look+1)/12f,1/15f,1/12f));
            Caption(54,25,172,14,nameLabel,8.5f,gold,TextAnchor.MiddleLeft);
            Caption(54,39,172,25,welcome,7.65f,paper,TextAnchor.MiddleLeft);
            ArtIcon(Panel(14,69,34,34),product);
            Caption(54,65,174,14,ItemInfo.All[product].Name,8.4f,gold,TextAnchor.MiddleLeft);
            Caption(54,79,174,13,orderText,7,paper,TextAnchor.MiddleLeft);
            GUI.DrawTexture(Panel(54,93,13,13),coin);
            Caption(70,92,156,15,orderTotal,9,gold,TextAnchor.MiddleLeft);
            Caption(9,109,226,18,reply,7.9f,unitPrice>c.Limit?wine:sage);
            Button(Sell,"Vender");Button(Haggle,"Alterar preço");Button(Refuse,"Recusar");
        }
        void DrawTrade(){
            Icon(Close,12);
            if(market==Market.Keypad){
                Caption(10,6,195,15,"Preço por unidade",8.5f,gold);
                ArtIcon(Panel(35,29,32,32),product);
                Caption(9,62,85,28,ItemInfo.All[product].Name,8,paper);
                Button(Panel(9,98,85,22),"Preço base");
                Caption(105,24,126,16,inputText,10,gold);
                for(int i=0;i<12;i++)Button(Pad(i),digits[i]);
                Button(Sell,"Cancelar");
                if(back==Market.Order&&Store.Request?.RefusedPrice>0)Button(Haggle,"Proposta");
                Button(Refuse,"Aplicar",buffer>0);return;
            }
            Button(BackShelf,"Balcão");Button(BookTab,"Histórico");
            Caption(118,6,40,14,Till.Open?(Till.Lines==0?"Sem itens":"Aberta"):"Fechada",7,Till.Open?sage:wine);
            Balance(161,6,57);
            switch(market){
                case Market.Stock:DrawShelf();break;
                case Market.Order:DrawOrder();break;
                case Market.History:
                    Caption(10,24,222,14,lifetime,7.3f,gold);
                    for(int i=historyAt;i<Mathf.Min(historyAt+4,Till.HistoryCount);i++){
                        int y=40+22*(i-historyAt);var r=Till.History(i);
                        ArtIcon(Panel(9,y,18,18),r.Product);
                        Caption(29,y,74,18,ItemInfo.All[r.Product].Name,7,paper,TextAnchor.MiddleLeft);
                        Caption(104,y,55,18,Shopper.Jobs[r.Buyer],6.7f,paper);
                        Caption(160,y,74,18,receipts[i],7,sage,TextAnchor.MiddleRight);
                    }
                    if(Till.HistoryCount==0)Caption(10,58,220,32,"O primeiro recibo ficará aqui.",8,paper);
                    Button(Prev,"<");Button(NextPage,">");Caption(28,133,33,18,historyPage,7,paper);break;
                case Market.Report:
                    Caption(10,27,224,20,"Fechamento da loja",10,gold);
                    Caption(10,47,224,14,report,7.6f,paper);
                    Caption(10,62,224,14,reportTotals,7.6f,sage);
                    if(Till.Best>0)ArtIcon(Panel(23,84,36,36),Till.Best);
                    Caption(58,82,156,17,"Mais vendido",7.4f,paper);
                    Caption(58,99,156,20,bestseller,8.4f,gold);
                    Button(Haggle,"Concluir");break;
            }
        }
    }
}
