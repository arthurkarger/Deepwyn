namespace Deepwyn
{
    // Surface landmarks, in pixels on the same axis as Town.json.
    public static class Voices
    {
        public const int Post=-1922;
        public static readonly int[] Places={-1964,-2747,662,1450,-6896,-428};
        public static readonly string[] Names={"Bento · ferreiro","Mira · comerciante","Anselmo · pescador",
            "Antero · explorador","Teodoro · historiador","Viajante do vau"};
        static readonly string[][] Lines={
            new[]{"Se trouxe minério, entre pela porta à esquerda. A gente conversa junto à bigorna.",
                "Meu pai ouvia o ferro antes de vê-lo. Dizia que a pedra cantava mais fino."},
            new[]{"As casas ficaram longe umas das outras porque cada família guardou um pedaço de mata.",
                "Até o inverno passado ainda chegavam cestos de cobre pela ponte."},
            new[]{"Numa noite sem lua, vi a água deste lago se mexer de baixo para cima.",
                "Depois ouvi o mesmo som nos poços. Dizem que há outro rio sob os nossos pés."},
            new[]{"Levei três noites para sair de lá. Voltei seguindo as marcas nas vigas.",
                "Se perder o caminho, abra a mochila. Dá para voltar à entrada por ali."},
            new[]{"A igreja veio depois da mina. O sino já era velho quando o penduraram aqui.",
                "Lá embaixo ele marcava a troca de turno. Um toque para descer, dois para subir."},
            new[]{"Você anda depressa para quem ainda escuta o próprio passo.",
                "Onde as raízes não encontram mais o sol, uma floresta aprendeu a respirar."}
        };
        public static string Line(int id,int page,Satchel bag)
        {
            if(page==1){
                switch(id){
                    case 0 when bag.Count(5)>0:return "Esse ferro na sua mochila tem um veio vermelho. A velha galeria ainda canta, então.";
                    case 1 when bag.Count(4)>0:return "Cobre nas suas mãos… Já tinha esquecido o verde que ele deixa nos dedos.";
                    case 2 when bag.Count(7)>0:return "É esse brilho aí na sua mochila. Foi o que eu vi pela água.";
                    case 3 when bag.Count(Satchel.Torch)<6:return "Tão pouca luz? Passe na loja do seu pai. Ele ainda guarda tochas no balcão.";
                    case 4 when bag.Count(6)>0:return "O ouro que trouxe explica por que continuaram descendo mesmo depois da enchente.";
                    case 5 when bag.Count(7)>0:return "Não é a pedra que brilha. É a lembrança da luz que ficou presa nela.";
                }
            }
            return Lines[id][page];
        }
    }
}
