Console.WriteLine("Realista");
Console.WriteLine("Gosto de trabalhar com ferramentas, máquinas ou objetos (0 a 4)");
int rr1 = int.Parse(Console.ReadLine());

while (rr1 < 0 || rr1 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    rr1 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Prefiro atividades práticas a discussões teóricas (0 a 4)");
int rr2 = int.Parse(Console.ReadLine());

while (rr2 < 0 || rr2 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    rr2 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Gosto de consertar, montar ou construir coisas (0 a 4)");
int rr3 = int.Parse(Console.ReadLine());

while (rr3 < 0 || rr3 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    rr3 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Prefiro ambientes organizados e tarefas manuais (0 a 4)");
int rr4 = int.Parse(Console.ReadLine());

while (rr4 < 0 || rr4 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    rr4 = int.Parse(Console.ReadLine());
}

int rrt = rr1 + rr2 + rr3 + rr4;

Console.WriteLine("Investigativo");
Console.WriteLine("Gosto de resolver problemas complexos (0 a 4)");
int ri1 = int.Parse(Console.ReadLine());

while (ri1 < 0 || ri1 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    ri1 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Tenho interesse em ciência, pesquisa ou experimentos (0 a 4)");
int ri2 = int.Parse(Console.ReadLine());

while (ri2 < 0 || ri2 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    ri2 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Gosto de analisar informações e entender como as coisas funcionam (0 a 4)");
int ri3 = int.Parse(Console.ReadLine());

while (ri3 < 0 || ri3 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    ri3 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Prefiro atividades que envolvam reflexão e lógica (0 a 4)");
int ri4 = int.Parse(Console.ReadLine());

while (ri4 < 0 || ri4 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    ri4 = int.Parse(Console.ReadLine());
}

int rit = ri1 + ri2 + ri3 + ri4;


Console.WriteLine("Artistico");
Console.WriteLine("Gosto de criar, desenhar, inventar ou expressar ideias (0 a 4)");
int ra1 = int.Parse(Console.ReadLine());

while (ra1 < 0 || ra1 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    ra1 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Prefiro atividades com liberdade e sem regras rígidas (0 a 4)");
int ra2 = int.Parse(Console.ReadLine());

while (ra2 < 0 || ra2 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    ra2 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Gosto de música, artes visuais, escrita ou atuação (0 a 4)");
int ra3 = int.Parse(Console.ReadLine());

while (ra3 < 0 || ra3 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    ra3 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Sou imaginativo(a) e busco formas diferentes de fazer as coisas (0 a 4)");
int ra4 = int.Parse(Console.ReadLine());

while (ra4 < 0 || ra4 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    ra4 = int.Parse(Console.ReadLine());
}

int rato = ra1 + ra2 + ra3 + ra4;


Console.WriteLine("Social");
Console.WriteLine("Gosto de ajudar, orientar ou cuidar de pessoas (0 a 4)");
int rs1 = int.Parse(Console.ReadLine());

while (rs1 < 0 || rs1 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    rs1 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Tenho facilidade para ouvir e compreender os outros (0 a 4)");
int rs2 = int.Parse(Console.ReadLine());

while (rs2 < 0 || rs2 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    rs2 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Prefiro atividades que envolvem ensinar ou apoiar alguém (0 a 4)");
int rs3 = int.Parse(Console.ReadLine());

while (rs3 < 0 || rs3 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    rs3 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Gosto de trabalhar em equipe e apoiar o bem-estar coletivo (0 a 4)");
int rs4 = int.Parse(Console.ReadLine());

while (rs4 < 0 || rs4 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    rs4 = int.Parse(Console.ReadLine());
}

int rst = rs1 + rs2 + rs3 + rs4;


Console.WriteLine("Empreendedor");
Console.WriteLine("Gosto de liderar, convencer ou motivar pessoas (0 a 4)");
int re1 = int.Parse(Console.ReadLine());

while (re1 < 0 || re1 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    re1 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Tenho iniciativa e gosto de tomar decisões (0 a 4)");
int re2 = int.Parse(Console.ReadLine());

while (re2 < 0 || re2 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    re2 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Prefiro desafios que envolvam resultados e metas (0 a 4)");
int re3 = int.Parse(Console.ReadLine());

while (re3 < 0 || re3 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    re3 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Gosto de criar projetos e colocar ideias em prática (0 a 4)");
int re4 = int.Parse(Console.ReadLine());

while (re4 < 0 || re4 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    re4 = int.Parse(Console.ReadLine());
}

int ret = re1 + re2 + re3 + re4;


Console.WriteLine("Convencional");
Console.WriteLine("Gosto de organizar, planejar e manter tudo em ordem (0 a 4)");
int rc1 = int.Parse(Console.ReadLine());

while (rc1 < 0 || rc1 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    rc1 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Prefiro atividades com regras claras e rotina (0 a 4)");
int rc2 = int.Parse(Console.ReadLine());

while (rc2 < 0 || rc2 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    rc2 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Gosto de trabalhar com documentos, tabelas ou registros (0 a 4)");
int rc3 = int.Parse(Console.ReadLine());

while (rc3 < 0 || rc3 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    rc3 = int.Parse(Console.ReadLine());
}

Console.WriteLine("Sou detalhista e cuidadoso com informações (0 a 4)");
int rc4 = int.Parse(Console.ReadLine());

while (rc4 < 0 || rc4 > 4)
{
    Console.WriteLine("Nota inválida, insira um número de 0 a 4");
    rc4 = int.Parse(Console.ReadLine());
}

int rct = rc1 + rc2 + rc3 + rc4;


if (rrt == 0 && rit == 0 && rato == 0 && rst == 0 && ret == 0 && rct == 0)
{
    Console.WriteLine("Você marcou 0 em todas as opções.");
    return;
}


if (rrt > rit && rrt > rato && rrt > rst && rrt > ret && rrt > rct)
{
    Console.WriteLine("Você é mais realista, suas opções de caminho são: Mecânica, Automação, Usinagem, Eletricidade, Plástico, Costura.");
}
else if (rit > rrt && rit > rato && rit > rst && rit > ret && rit > rct)
{
    Console.WriteLine("Você é mais investigativo, suas opções são: Tecnologia da Informação, Eletroeletrônica, Manutenção, Plástico.");
}
else if (rato > rrt && rato > rit && rato > rst && rato > ret && rato > rct)
{
    Console.WriteLine("Você é mais artístico, suas opções são: Design de Produto, Impressão 3D, Comunicação Visual, Costura.");
}
else if (rst > rrt && rst > rit && rst > rato && rst > ret && rst > rct)
{
    Console.WriteLine("Você é mais sociável, suas opções são: Segurança do Trabalho, Educação, Saúde Ocupacional.");
}
else if (ret > rrt && ret > rit && ret > rato && ret > rst && ret > rct)
{
    Console.WriteLine("Você é mais visionário, suas opções são: Gestão, Vendas Técnicas, Logística.");
}
else if (rct > rrt && rct > rit && rct > rato && rct > rst && rct > ret)
{
    Console.WriteLine("Você é mais convencional, suas opções são: Administração, Controle de Qualidade, Planejamento.");
}

// EMPATES
else if (rrt == rit)
{
    Console.WriteLine("Você é um investigador realista, opções: Mecânica, Automação, Usinagem, Eletricidade, Plástico, Costura, TI, Eletroeletrônica, Manutenção.");
}
else if (rrt == rato)
{
    Console.WriteLine("Você é um artista realista, opções: Mecânica, Automação, Usinagem, Eletricidade, Plástico, Costura, Design de Produto, Impressão 3D, Comunicação Visual.");
}
else if (rrt == rst)
{
    Console.WriteLine("Você é um realista sociável, opções: Mecânica, Automação, Usinagem, Eletricidade, Plástico, Costura, Segurança do Trabalho, Educação, Saúde Ocupacional.");
}
else if (rrt == ret)
{
    Console.WriteLine("Você é um visionário realista, opções: Mecânica, Automação, Usinagem, Eletricidade, Plástico, Costura, Gestão, Vendas Técnicas, Logística.");
}
else if (rrt == rct)
{
    Console.WriteLine("Você é um realista convencional, opções: Mecânica, Automação, Usinagem, Eletricidade, Plástico, Costura, Administração, Planejamento.");
}
else if (rit == rato)
{
    Console.WriteLine("Você é um investigador artístico, opções: TI, Eletroeletrônica, Manutenção, Plástico, Design de Produto, Impressão 3D, Comunicação Visual, Costura.");
}
else if (rit == rst)
{
    Console.WriteLine("Você é um investigador sociável, opções: TI, Eletroeletrônica, Manutenção, Plástico, Segurança do Trabalho, Educação, Saúde Ocupacional.");
}
else if (rit == ret)
{
    Console.WriteLine("Você é um investigador visionário, opções: TI, Eletroeletrônica, Manutenção, Plástico, Gestão, Vendas Técnicas, Logística.");
}
else if (rit == rct)
{
    Console.WriteLine("Você é um investigador convencional, opções: TI, Eletroeletrônica, Manutenção, Plástico, Administração, Controle de Qualidade, Planejamento.");
}
else if (rato == rst)
{
    Console.WriteLine("Você é um artista sociável, opções: Design de Produto, Impressão 3D, Comunicação Visual, Costura, Segurança do Trabalho, Educação, Saúde Ocupacional.");
}
else if (rato == ret)
{
    Console.WriteLine("Você é um artista visionário, opções: Design de Produto, Impressão 3D, Comunicação Visual, Gestão, Vendas Técnicas, Logística.");
}
else if (rato == rct)
{
    Console.WriteLine("Você é um artista convencional, opções: Design de Produto, Impressão 3D, Comunicação Visual, Administração, Controle de Qualidade, Planejamento.");
}
else if (rst == ret)
{
    Console.WriteLine("Você é um sociável visionário, opções: Segurança do Trabalho, Educação, Saúde Ocupacional, Gestão, Vendas Técnicas, Logística.");
}
else if (rst == rct)
{
    Console.WriteLine("Você é um sociável convencional, opções: Segurança do Trabalho, Educação, Saúde Ocupacional, Administração, Controle de Qualidade, Planejamento.");
}
else if (ret == rct)
{
    Console.WriteLine("Você é um visionário convencional, opções: Gestão, Vendas Técnicas, Logística, Administração, Controle de Qualidade, Planejamento.");
}
else
{
    Console.WriteLine("Dois ou mais perfis empataram! Você possui um perfil múltiplo.");
}
