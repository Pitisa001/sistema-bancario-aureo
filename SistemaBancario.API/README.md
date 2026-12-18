# Sistema Bancário

Aplicação web para gerenciamento de usuários, contas bancárias e movimentações financeiras. O projeto reúne uma API REST em ASP.NET Core, persistência em MySQL e uma interface web servida pela própria aplicação.

## 1. Objetivo do sistema

Permitir que clientes criem acesso ao sistema, gerenciem suas contas e consultem e realizem operações financeiras. A aplicação também oferece recursos administrativos para usuários autorizados.

## 2. Funcionalidades

- Cadastro de clientes e autenticação por e-mail e senha.
- Autorização de requisições por token JWT.
- Abertura de contas com saldo inicial zero, consulta, atualização permitida e encerramento lógico de contas.
- Depósitos e saques com registro no histórico financeiro.
- Transferências entre contas cadastradas no sistema.
- Consulta de extrato por conta.
- Consulta e atualização do perfil, alteração de senha e encerramento do cadastro.
- Consulta de notificações baseadas nas movimentações recentes.
- Consultas administrativas de indicadores e usuários.
- Interface web com dashboard e páginas de movimentação, contas, perfil e segurança.

## 3. Tecnologias utilizadas

| Tecnologia | Utilização |
|---|---|
| .NET 10 / ASP.NET Core | API REST e hospedagem da interface web |
| C# | Implementação do backend |
| Entity Framework Core 9 | Mapeamento objeto-relacional e migrations |
| Pomelo.EntityFrameworkCore.MySql 9 | Integração do EF Core com MySQL |
| MySQL 8 ou superior | Banco de dados relacional |
| JWT Bearer | Autenticação das rotas protegidas |
| BCrypt.Net-Next | Hash de senhas |
| Swagger / OpenAPI | Documentação e teste dos endpoints |
| HTML, CSS e JavaScript | Interface web |

## 4. Requisitos

- Windows, Linux ou macOS.
- .NET SDK 10 instalado.
- MySQL 8.0 ou superior em execução.
- Visual Studio 2026, Visual Studio Code ou terminal.
- Acesso ao banco MySQL com permissão para criar/alterar tabelas durante a aplicação das migrations.

Confira as instalações:

```bash
dotnet --version
mysql --version
```

## 5. Configuração do banco de dados

Crie um banco para a aplicação. Exemplo:

```sql
CREATE DATABASE sistema_bancario
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;
```

Recomenda-se criar um usuário MySQL exclusivo para a aplicação e conceder acesso somente ao banco utilizado. Evite utilizar o usuário `root` na execução normal.

### Connection string

Entre na pasta do projeto, onde está o arquivo `SistemaBancario.API.csproj`:

```bash
cd SistemaBancario.API
```

Configure a connection string por User Secrets. Substitua os valores de exemplo pelos dados do seu ambiente:

**PowerShell:**

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=sistema_bancario;User=sistema_app;Password=SUA_SENHA;"
```

O arquivo `appsettings.json` não armazena credenciais. A connection string vazia nele é intencional: a aplicação exige que ela seja fornecida por User Secrets ou variável de ambiente.

### Chave JWT

Gere uma chave aleatória com pelo menos 32 bytes. No PowerShell:

```powershell
$bytes = New-Object byte[] 48
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$jwtKey = [Convert]::ToBase64String($bytes)
$rng.Dispose()
dotnet user-secrets set "Jwt:Key" $jwtKey
```

O `Jwt:Issuer` e o `Jwt:Audience` já possuem valores padrão não secretos no `appsettings.json`. Não publique a chave JWT, senhas ou connection strings no Git.

## 6. Instalação e execução

Na pasta `SistemaBancario.API`, execute:

```bash
dotnet restore
dotnet build
```

Instale a ferramenta de migrations compatível com a versão do pacote EF Tools utilizada pelo projeto, caso ainda não esteja instalada:

```bash
dotnet tool install --global dotnet-ef --version 9.0.0
```

Se já possuir outra versão instalada, atualize-a:

```bash
dotnet tool update --global dotnet-ef --version 9.0.0
```

Confira as migrations disponíveis:

```bash
dotnet ef migrations list
```

Aplique as migrations ao banco configurado na connection string:

```bash
dotnet ef database update
```

Inicie a aplicação:

```bash
dotnet run
```

Em ambiente de desenvolvimento, o projeto abre a interface e o Swagger automaticamente quando consegue identificar o endereço HTTP. Os endereços locais também podem ser consultados no terminal e em `Properties/launchSettings.json`.

- Interface web: `/` ou `/index.html`
- Swagger: `/swagger`
- Verificação da API: `/health`
- Verificação da conexão com o banco: `/health/db`

O Swagger fica habilitado automaticamente em Development. Em Production, permanece desabilitado por padrão.

## 7. Endpoints da API

As rotas abaixo são relativas à raiz da aplicação. Exceto cadastro, login e health checks, as rotas exigem o cabeçalho:

```http
Authorization: Bearer SEU_TOKEN_JWT
```

### 7.1 Autenticação

| Método | Endpoint | Acesso | Descrição |
|---|---|---|---|
| POST | `/api/Auth/registrar` | Público | Cadastra um cliente |
| POST | `/api/Auth/login` | Público | Autentica e retorna token JWT |

Exemplo de cadastro:

```json
{
  "nome": "Maria da Silva",
  "email": "maria@example.com",
  "senha": "UmaSenhaForte123!"
}
```

Exemplo de login:

```json
{
  "email": "maria@example.com",
  "senha": "UmaSenhaForte123!"
}
```

O cadastro público cria usuário com perfil `Cliente`. A senha deve ter entre 12 e 72 caracteres, respeitando também o limite de 72 bytes do BCrypt.

### 7.2 Contas

| Método | Endpoint | Acesso | Descrição |
|---|---|---|---|
| GET | `/api/Contas` | Autenticado | Lista as contas do usuário autenticado |
| GET | `/api/Contas/{id}` | Proprietário ou Admin | Consulta uma conta |
| POST | `/api/Contas` | Autenticado | Cria uma conta |
| PUT | `/api/Contas/{id}` | Proprietário ou Admin | Atualiza tipo/estado da conta |
| DELETE | `/api/Contas/{id}` | Proprietário ou Admin | Encerra logicamente uma conta |
| GET | `/api/Contas/admin/todas` | Admin | Lista todas as contas |

Exemplo de criação:

```json
{
  "tipo": 1,
  "saldoInicial": 0
}
```

Tipos de conta: `1` Corrente, `2` Poupanca e `3` Empresarial. O encerramento de conta não apaga os registros: a conta é marcada como inativa e o histórico é preservado. A exclusão física de contas com transações é bloqueada pela chave estrangeira. A conta precisa estar com saldo zero. Contas novas são abertas sem saldo; depósitos devem ser registrados pelo endpoint próprio. Contas encerradas não podem ser reativadas e o tipo de conta não pode ser alterado depois da primeira movimentação. Contas novas sempre começam com saldo zero.

### 7.3 Depósitos, saques e extrato

| Método | Endpoint | Acesso | Descrição |
|---|---|---|---|
| POST | `/api/Transacoes/{contaId}/depositar` | Proprietário ou Admin | Realiza depósito |
| POST | `/api/Transacoes/{contaId}/sacar` | Proprietário ou Admin | Realiza saque |
| GET | `/api/Transacoes/{contaId}/extrato` | Proprietário ou Admin | Consulta o extrato da conta |

Exemplo de depósito ou saque:

```json
{
  "valor": 100.00,
  "descricao": "Movimentação bancária"
}
```

O valor deve ser maior que zero e não pode ultrapassar o limite de validação do endpoint. As movimentações são registradas no histórico e atualizam o saldo dentro de uma transação no banco de dados. Esta versão ainda não implementa chave de idempotência para repetição segura de requisições financeiras. Antes de uso real ou produção, implemente e teste idempotência para depósitos, saques e transferências, além de testes de concorrência, reconciliação e auditoria.

### 7.4 Transferências internas

| Método | Endpoint | Acesso | Descrição |
|---|---|---|---|
| POST | `/api/Transferencias` | Autenticado | Transfere entre contas do sistema |

Exemplo:

```json
{
  "contaOrigemId": 1,
  "contaDestinoId": 2,
  "valor": 50.00,
  "descricao": "Transferência pessoal"
}
```

A conta de origem deve pertencer ao usuário autenticado. As duas contas precisam existir e estar ativas, devem ser diferentes e a origem deve possuir saldo suficiente. A operação registra a saída e a entrada no histórico das respectivas contas.

### 7.5 Perfil e segurança

| Método | Endpoint | Acesso | Descrição |
|---|---|---|---|
| GET | `/api/usuarios/me` | Autenticado | Consulta o perfil |
| PUT | `/api/usuarios/me` | Autenticado | Atualiza o nome |
| PUT | `/api/usuarios/me/senha` | Autenticado | Altera a senha |
| DELETE | `/api/usuarios/me` | Autenticado | Solicita encerramento do cadastro |

Atualização do perfil:

```json
{
  "nome": "Maria da Silva"
}
```

Alteração de senha:

```json
{
  "senhaAtual": "SenhaAtual123!",
  "novaSenha": "NovaSenhaForte456!"
}
```

Encerramento do cadastro:

```json
{
  "senha": "NovaSenhaForte456!"
}
```

O encerramento exige senha válida, contas encerradas e saldos zerados. O cadastro é desativado e os registros financeiros são preservados. A versão do token é incrementada para invalidar sessões anteriores.

### 7.6 Notificações

| Método | Endpoint | Acesso | Descrição |
|---|---|---|---|
| GET | `/api/notificacoes?limite=20` | Autenticado | Lista movimentações recentes do usuário |

O parâmetro `limite` aceita valores de 1 a 100. Os itens são derivados das transações registradas.

### 7.7 Administração

| Método | Endpoint | Acesso | Descrição |
|---|---|---|---|
| GET | `/api/admin/resumo` | Admin | Consulta indicadores gerais |
| GET | `/api/admin/usuarios` | Admin | Lista usuários com paginação e busca |

Parâmetros opcionais de `/api/admin/usuarios`: `busca`, `pagina` e `tamanho`. O tamanho é limitado a 100 registros por página. O cadastro público não permite que o usuário escolha o perfil administrativo; a atribuição de `Admin` deve ser feita por procedimento controlado.

### 7.8 Saúde da aplicação

| Método | Endpoint | Acesso | Descrição |
|---|---|---|---|
| GET | `/health` | Público | Verifica a disponibilidade da aplicação |
| GET | `/health/db` | Público | Verifica a conectividade com o banco |

## 8. Regras de negócio

- O cadastro público cria usuários com perfil `Cliente`; o perfil não pode ser escolhido no formulário de cadastro.
- As senhas são armazenadas usando hash BCrypt, nunca em texto puro.
- As rotas protegidas exigem JWT válido; o sistema também verifica se o usuário permanece ativo e se a versão do token continua válida.
- Clientes só podem consultar e movimentar suas próprias contas. As rotas administrativas exigem o papel `Admin`.
- Contas podem ser Corrente, Poupanca ou Empresarial.
- Depósitos aumentam o saldo e criam um lançamento de depósito.
- Saques reduzem o saldo e criam um lançamento de saque. O saldo deve cobrir o valor solicitado e a taxa aplicável.
- Taxa de saque: conta Corrente, R$ 2,50; conta Poupanca, sem taxa; conta Empresarial, 1,5% do valor sacado.
- Transferências são internas, entre contas diferentes e ativas. O usuário precisa ser proprietário da conta de origem; o saldo deve ser suficiente.
- Depósitos, saques e transferências atualizam saldo e histórico dentro de transações de banco de dados.
- Uma conta só pode ser encerrada com saldo igual a zero. O encerramento é lógico e preserva o histórico.
- O cadastro só pode ser encerrado quando todas as contas estiverem inativas e sem saldo. O histórico financeiro é mantido.

## 9. Estrutura do projeto

```text
SistemaBancario.API/
├── Controllers/       # Endpoints HTTP
├── Data/              # Contexto e configuração do EF Core
├── DTOs/              # Contratos e validação das requisições
├── Enums/             # Tipos de conta e transação
├── Middlewares/       # Tratamento padronizado de exceções
├── Migrations/        # Evolução do schema do banco
├── Models/            # Entidades persistidas
├── Properties/        # Configurações de execução local
├── Repositories/      # Consultas e persistência
├── Services/          # Regras e operações do sistema
├── wwwroot/           # Interface HTML, CSS e JavaScript
├── appsettings.json   # Configurações não secretas
└── SistemaBancario.API.csproj
```

## 10. Migrations e atualização do banco

O projeto inclui as migrations:

- `20261203162913_InitialCreate`: estrutura inicial das tabelas.
- `20261216170000_AddUserLifecycle`: campos e controle do ciclo de vida do usuário.
- `20261218143000_PreventTransactionHistoryCascade`: impede que a exclusão física de uma conta apague em cascata seu histórico de transações.

Para conferir o estado do banco:

```bash
dotnet ef migrations list
```

Para aplicar migrations pendentes:

```bash
dotnet ef database update
```

Faça backup antes de alterações de schema. Execute esses comandos somente depois de confirmar que a connection string aponta para o banco correto. O comando `database update` não cria uma cópia de segurança.

## 11. Testes manuais recomendados

1. Verifique `/health` e `/health/db`.
2. Registre um cliente e faça login.
3. Tente acessar uma rota protegida sem token e confirme a resposta `401`.
4. Crie uma conta e consulte a lista de contas.
5. Faça um depósito, consulte o saldo e confira o extrato.
6. Faça um saque válido e teste também um saque acima do saldo disponível.
7. Crie uma segunda conta e realize uma transferência entre as duas.
8. Tente transferir para a própria conta e tente usar uma conta de origem de outro usuário.
9. Atualize o perfil e altere a senha; confirme que o token anterior deixa de ser aceito após a alteração de senha.
10. Confirme que a abertura de conta sempre começa com saldo zero e que a API rejeita saldo inicial positivo.
11. Teste o encerramento de conta com saldo diferente de zero e depois com saldo zero.
12. Consulte as rotas de administração com usuário Cliente e com usuário Admin.
13. Confirme que a exclusão física de uma conta com transações é bloqueada pelo banco.

## 12. Execução em produção

Para publicar a aplicação, utilize um serviço compatível com .NET 10 ou um container e um banco MySQL gerenciado. Configure no ambiente de hospedagem, usando o gerenciador de segredos do provedor:

- `ASPNETCORE_ENVIRONMENT=Production`
- `ASPNETCORE_URLS` conforme a porta fornecida pelo serviço
- `ConnectionStrings__DefaultConnection` com a connection string do MySQL
- `Jwt__Key` com uma chave aleatória de pelo menos 32 bytes
- `Jwt__Issuer` e `Jwt__Audience` compatíveis com os valores da aplicação
- `Swagger__Enabled=false`

Configure HTTPS, firewall do banco, backups, monitoramento e política de retenção. Aplique migrations como etapa controlada da publicação. Não exponha o banco diretamente à internet e não inclua credenciais no repositório.

A publicação em nuvem precisa ser realizada e validada no provedor escolhido; este repositório não representa um deploy já realizado.

## 13. Observações

- A aplicação não executa migrations automaticamente ao iniciar. A atualização do schema é uma etapa explícita.
- A connection string e a chave JWT são obrigatórias para iniciar a API.
- A interface web é servida pela própria aplicação ASP.NET Core em `wwwroot`.
- As notificações disponíveis nesta versão refletem as movimentações recentes; não representam envio de mensagens por e-mail ou push.
