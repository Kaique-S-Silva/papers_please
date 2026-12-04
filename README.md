# Papers, Please — Sistema Gerenciador de Papelaria

Atividade Final da disciplina **Programação Visual** (UNINOVE, 2026).

Sistema desktop para gerenciar uma papelaria. Cobre o cadastro de produtos, clientes, fornecedores e promoções, as vendas no caixa com baixa automática do estoque, os pedidos de compra com entrada no estoque, o controle de estoque e os relatórios. Foi feito em **C# Windows Forms** com banco de dados **MySQL** e uma camada de acesso a dados (**DAO**).

![Painel principal](docs/screenshots/02_painel_principal.png)

---

## Sumário

- [Integrantes](#integrantes)
- [Objetivo](#objetivo)
- [Tecnologias](#tecnologias)
- [Funcionalidades](#funcionalidades)
- [Perfis de usuário](#perfis-de-usuário)
- [Modelo do banco de dados](#modelo-do-banco-de-dados)
- [Estrutura do projeto](#estrutura-do-projeto)
- [Instalação](#instalação)
- [Criação do banco de dados](#criação-do-banco-de-dados)
- [Execução](#execução)
- [Screenshots](#screenshots)
- [Licença](#licença)

---

## Integrantes

| Nome | RA |
|------|----|
| Kaique S Silva | 924202259 |

---

## Objetivo

Desenvolver um sistema completo para o gerenciamento de uma papelaria, aplicando o conteúdo da disciplina:

- modelagem conceitual (MER) e modelagem física do banco de dados;
- banco de dados MySQL com relacionamentos entre tabelas, incluindo relacionamentos N:N;
- interface em C# Windows Forms;
- CRUDs com programação orientada a objetos;
- camada de acesso a dados (DAO) integrando a aplicação ao banco;
- controle de estoque e vendas;
- documentação técnica e uso do GitHub.

---

## Tecnologias

| Item | Versão |
|------|--------|
| C# / .NET (Windows Forms) | .NET 9 (`net9.0-windows`) |
| MySQL Server | 8.0 |
| Driver MySQL | `MySql.Data` 26.10.0 (pacote NuGet) |
| IDE | Visual Studio 2022 (17.12 ou mais recente) |
| Modelagem conceitual | [brModelo](https://app.brmodeloweb.com/publicview/6b087e4d84c72ee6e6636c01) |
| Modelagem física | MySQL Workbench |

---

## Funcionalidades

**Acesso**
- Login com usuário e senha. As senhas são guardadas como hash SHA-256, nunca em texto puro.
- Cada perfil vê só os menus do seu trabalho (veja [Perfis de usuário](#perfis-de-usuário)).

**Cadastros (CRUD)**

Todos os cadastros têm inclusão, alteração, exclusão, pesquisa, opção de mostrar os registros inativos e validação dos campos. A exclusão é lógica: o registro fica inativo e continua no histórico.

- **Categorias** de produtos.
- **Produtos**: categoria, código de barras, marca, preço de custo e de venda, unidade, estoque mínimo e localização.
- **Clientes**: CPF, e-mail e CEP validados.
- **Fornecedores**: CNPJ validado, mais a lista de **produtos que cada fornecedor vende**, com código no fornecedor, custo e prazo de entrega.
- **Promoções**: período de validade e a lista de **produtos da promoção**, com o percentual de desconto de cada um.
- **Usuários**: perfil e senha. O administrador não consegue excluir nem rebaixar a si mesmo.

**Vendas**
- **Nova venda (F2)**: cliente opcional ("Consumidor final"), forma de pagamento, desconto e total calculado automaticamente.
- O desconto das promoções vigentes entra sozinho no preço.
- Não deixa vender mais do que há em estoque.
- Venda, itens, baixa do estoque e movimentações são gravados em uma **única transação**: ou grava tudo, ou nada.
- **Consultar vendas**: lista por período, mostra os itens de cada venda e tem os totais do período. O administrador pode cancelar uma venda, e os itens voltam para o estoque.

**Compras**
- **Novo pedido de compra**: lista os produtos do fornecedor escolhido e sugere o custo cadastrado no fornecedor.
- **Consultar pedidos**: o botão **Receber** dá entrada de todos os itens no estoque, em uma transação. Também dá para cancelar um pedido em aberto.

**Estoque**
- Posição do estoque, com destaque para os produtos abaixo do mínimo.
- Histórico de movimentações de cada produto.
- Lançamentos manuais: entrada (ajuste ou devolução) e saída (ajuste ou perda).
- Não permite saída maior que o saldo.

**Relatórios e painel**
- **Painel principal**: vendas e faturamento do dia, faturamento do mês, quantidade de produtos com estoque baixo e de pedidos em aberto.
- **Relatórios**, todos com resumo de totais e exportação para **CSV** (abre direto no Excel):
  - histórico de vendas;
  - vendas por dia;
  - produtos mais vendidos;
  - vendas por forma de pagamento;
  - posição do estoque;
  - estoque baixo;
  - movimentações de estoque;
  - pedidos de compra.

---

## Perfis de usuário

| Perfil | O que acessa |
|--------|--------------|
| **ADMIN** (administrador) | Tudo, inclusive Usuários, Promoções, Relatórios e o cancelamento de vendas |
| **SALESPERSON** (vendedor) | Cadastros e Vendas |
| **STOCK_CLERK** (estoquista) | Cadastros, Compras e Estoque |

Usuários criados pela massa de teste:

| Perfil | Usuário | Senha |
|--------|---------|-------|
| ADMIN | `admin` | `admin123` |
| SALESPERSON | `ana.souza` | `123456` |
| SALESPERSON | `bruno.lima` | `123456` |
| STOCK_CLERK | `carla.mendes` | `123456` |

> Essas contas são só para demonstração.

---

## Modelo do banco de dados

O banco tem **14 tabelas** e **4 relacionamentos N:N**:

| N:N | Tabela associativa | Dados do relacionamento |
|-----|--------------------|-------------------------|
| Venda ↔ Produto | `sale_items` | quantidade, preço unitário, desconto, subtotal |
| Pedido de compra ↔ Produto | `purchase_order_items` | quantidade, custo unitário, subtotal |
| Fornecedor ↔ Produto | `supplier_products` | código no fornecedor, custo, prazo de entrega |
| Promoção ↔ Produto | `special_offer_products` | percentual de desconto |

As regras de integridade ficam no próprio banco: chaves primárias e estrangeiras, `NOT NULL`, `UNIQUE` (CPF, CNPJ, código de barras, login) e `CHECK` (preços e quantidades não negativos, período da promoção válido, estoque nunca negativo).

**Modelo físico** (MySQL Workbench):

![Modelo físico](docs/Modelagem/Modelo%20fisico/modelo_fisico.png)

**Documentação da modelagem:**
- [Modelagem do sistema (PDF)](docs/Modelagem/Modelagem%20do%20sistema.pdf): modelo físico e modelo conceitual.
- [Modelo conceitual (PDF)](docs/Modelagem/modelo_conceitual.pdf).
- [Modelo conceitual no brModelo](https://app.brmodeloweb.com/publicview/6b087e4d84c72ee6e6636c01).
- [Arquivo do MySQL Workbench (.mwb)](docs/Modelagem/Modelo%20fisico/modelo_fisico.mwb).

---

## Estrutura do projeto

```
papers_please/
├── database/
│   ├── 01_setup_database.sql      # cria o banco, as 14 tabelas e o usuário do projeto
│   └── 02_massa_de_teste.sql      # dados de demonstração (apaga e recria tudo)
├── docs/
│   ├── Modelagem/                 # MER, modelo físico (PDF, PNG e .mwb)
│   └── screenshots/               # imagens usadas neste README
├── src/
│   ├── Conexao/                   # DBConnection: string de conexão com o MySQL
│   ├── Model/                     # classes de entidade (uma por tabela)
│   ├── DAO/                       # acesso a dados: todo o SQL fica aqui, sempre parametrizado
│   ├── Forms/
│   │   ├── FrmBase.cs             # formulário base: tema e validações comuns
│   │   ├── FrmLogin.cs, FrmPrincipal.cs
│   │   ├── Cadastros/             # FrmCadastroBase (CRUD genérico) + um formulário por cadastro
│   │   ├── Vendas/  Compras/  Estoque/  Relatorios/
│   │   └── Componentes/           # CardIndicador (cards do painel e dos totais)
│   └── Util/                      # sessão, hash de senha, validador, mensagens, tema
├── Program.cs                     # testa a conexão e abre o login
└── papers_please.sln
```

Os cadastros usam **herança visual**: `FrmCadastroBase` traz pronto o fluxo de Novo, Salvar, Excluir, Cancelar, pesquisa e grade. Cada cadastro só sobrescreve o que é específico dele, como os campos, as validações e qual DAO usar.

---

## Instalação

Pré-requisitos:

1. **Windows 10 ou 11**.
2. **MySQL Server 8.0**, com um cliente para rodar scripts, como o MySQL Workbench ou o `mysql` da linha de comando.
3. **Visual Studio 2022** com a carga de trabalho **Desenvolvimento para desktop com .NET**, que já inclui o SDK do .NET 9. 

Clone o repositório:

```bash
git clone https://github.com/Kaique-S-Silva/papers_please.git
cd papers_please
```

O pacote `MySql.Data` é baixado sozinho pelo NuGet na primeira compilação.

---

## Criação do banco de dados

1. Abra o MySQL Workbench e conecte com um usuário que possa criar bancos e usuários (por exemplo, `root`).
2. Abra e execute **`database/01_setup_database.sql`**. Ele cria:
   - o banco `papers_please` e as 14 tabelas;
   - o usuário `papelaria` com a senha `1234`, com acesso só a esse banco.
3. Abra e execute **`database/02_massa_de_teste.sql`** para carregar os dados de demonstração:
   - 4 usuários, 6 categorias, 26 produtos, 10 clientes e 5 fornecedores;
   - vendas, pedidos de compra, promoções e movimentações de estoque.

   Esse script **apaga os dados existentes** antes de inserir. Pode ser executado de novo sempre que quiser voltar ao estado inicial.

Pela linha de comando, o equivalente é:

```bash
mysql -u root -p < database/01_setup_database.sql
mysql -u root -p --default-character-set=utf8mb4 < database/02_massa_de_teste.sql
```

### Configurar a conexão

A string de conexão fica em [`src/Conexao/DBConnection.cs`](src/Conexao/DBConnection.cs):

```csharp
"server=localhost;port=3308;database=papers_please;user=papelaria;password=1234;..."
```

O projeto está configurado para a **porta 3308**. A instalação padrão do MySQL usa a **3306**: nesse caso, troque `port=3308` por `port=3306`. Se você mudou a senha do usuário `papelaria`, ajuste `password` também.

---

## Execução

**Pelo Visual Studio:** abra `papers_please.sln` e pressione **F5**.

**Pela linha de comando:**

```bash
dotnet run --project papers_please.csproj
```

Ao abrir, o sistema testa a conexão com o banco. Se ela falhar, mostra o motivo, por exemplo "porta errada" ou "acesso negado". Com a conexão funcionando, entre com um dos [usuários de teste](#perfis-de-usuário). O `admin` vê todas as telas.

---

## Screenshots

| | |
|---|---|
| **Login**<br>![Login](docs/screenshots/01_login.png) | **Cadastro de produtos**<br>![Cadastro de produtos](docs/screenshots/03_cadastro_produtos.png) |
| **Nova venda**<br>![Nova venda](docs/screenshots/04_nova_venda.png) | **Consultar vendas**<br>![Consultar vendas](docs/screenshots/05_consultar_vendas.png) |
| **Novo pedido de compra**<br>![Pedido de compra](docs/screenshots/06_pedido_compra.png) | **Consultar pedidos**<br>![Consultar pedidos](docs/screenshots/07_consultar_pedidos.png) |
| **Estoque**<br>![Estoque](docs/screenshots/08_estoque.png) | **Relatórios**<br>![Relatórios](docs/screenshots/09_relatorios.png) |
| **Promoções**<br>![Promoções](docs/screenshots/10_promocoes.png) | **Produtos da promoção**<br>![Produtos da promoção](docs/screenshots/11_produtos_promocao.png) |

---

## Licença

Distribuído sob a licença MIT. Veja [LICENSE.txt](LICENSE.txt).
