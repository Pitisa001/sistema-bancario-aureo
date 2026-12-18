# Documento de arquitetura — Sistema Bancário

## Visão geral

A solução é uma API REST ASP.NET Core organizada em camadas lógicas dentro de um único projeto. A interface Bootstrap é servida em `wwwroot` e consome os endpoints `/api` na mesma origem.

## Camadas e responsabilidades

- **Controllers:** recebem HTTP, aplicam autenticação/autorização declarativa e chamam serviços.
- **DTOs:** definem contratos públicos e validação de entrada; entidades não são retornadas diretamente.
- **Services:** implementam regras de negócio, autorização por propriedade e orquestração.
- **Repositories:** encapsulam consultas e persistência com EF Core.
- **Models:** representam `Usuario`, `Conta` e `Transacao`.
- **Data:** configura relacionamentos, índices e precisão decimal.
- **Middlewares:** padronizam exceções e ocultam detalhes internos.

## Modelo de dados

- `Usuario` 1:N `Conta`.
- `Conta` 1:N `Transacao`.
- `Usuarios.Email` e `Contas.NumeroConta` possuem unicidade.
- `Conta.Saldo`, `Transacao.Valor` e `Transacao.TaxaAplicada` usam `decimal(18,2)`.
- A exclusão lógica de contas preserva as transações relacionadas.

## Fluxo de autenticação

1. O cliente registra nome, e-mail e senha.
2. A API normaliza o e-mail, calcula o hash BCrypt e cria o usuário com perfil fixo `Cliente`.
3. O login verifica o hash e emite JWT com identificador, nome, e-mail e perfil.
4. Endpoints de contas e transações exigem JWT.
5. Serviços verificam a propriedade da conta; o perfil `Admin` tem acesso administrativo conforme as rotas existentes.

## Integridade de transações

Depósitos e saques abrem transação MySQL com isolamento `Serializable`. A alteração do saldo e a inserção do lançamento são persistidas no mesmo escopo transacional. Se qualquer etapa falhar, a transação não é confirmada.

## Segurança aplicada nesta revisão

- Cadastro público não aceita atribuição de perfil.
- Segredos removidos dos arquivos versionados e exigidos via User Secrets/ambiente.
- Validação JWT completa e chave mínima de 32 bytes.
- Rate limit em cadastro e login.
- CORS por lista explícita de origens.
- Cabeçalhos HTTP básicos de segurança.
- Respostas ProblemDetails sem stack trace/detalhes internos.
- Renderização de dados da API no frontend via `textContent`/DOM, evitando interpolar conteúdo remoto em `innerHTML`.
- Sessão do navegador movida para `sessionStorage`; não elimina o risco de XSS.

## Limitações conhecidas e próximos passos

- Criar testes unitários e de integração xUnit/TestServer com MySQL de teste.
- Adicionar paginação formal ao extrato mantendo uma versão compatível da rota atual.
- Considerar idempotency key para operações financeiras e retry específico para deadlocks.
- Adicionar auditoria persistente, correlation ID distribuído e health check de prontidão do banco.
- Para produção, migrar autenticação do navegador para BFF/cookie HttpOnly com proteção CSRF.
- Separar projetos Domain/Application/Infrastructure somente quando o crescimento do domínio justificar a complexidade.
