# Banco API (versão simplificada)

Mesma API do desafio, mas com **SQLite**: o banco é o arquivo `banco.db`, criado sozinho na primeira
execução. Não precisa instalar MySQL, nem rodar migrations, nem a ferramenta `dotnet-ef`.

## Como rodar

1. Extraia o zip em uma pasta simples, por exemplo `C:\dev` (evite Downloads e Desktop).
2. Dê dois cliques em `Iniciar.bat`. Ele roda `dotnet run` e abre o navegador.
3. Se o navegador não abrir, acesse:
   - Tela do banco: http://localhost:5080
   - Swagger: http://localhost:5080/swagger

Para parar, feche a janela preta ou aperte Ctrl + C nela.

## Logins

- Administrador: `admin@banco.com` / `Admin@123`
- Cliente: use o formulário "Criar usuário" da tela.

## Zerar tudo

Pare a API e apague o arquivo `BancoApi\banco.db`. Ele é recriado na próxima execução.

## Regras

- Taxa de saque: Corrente R$ 2,50 fixa; Empresarial 1,5% do valor; Poupança isenta.
- Saque só passa se `valor + taxa <= saldo`.
- Cliente só acessa as próprias contas (JWT). Admin consulta e encerra qualquer conta.
