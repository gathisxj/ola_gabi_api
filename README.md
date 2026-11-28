# ola_gabi_api

API ASP.NET Core (.NET 10) que gera respostas curtas de apoio emocional para o site Olá, Gabi usando o Google Gemini 3.1 Flash-Lite. O site transforma o texto digitado em uma frase genérica de uma lista fixa. A API valida essa frase antes de enviá-la ao Google e mantém a chave no servidor.

## Executar localmente

1. Instale o SDK .NET 10 e abra a pasta `ola_gabi_api` no Visual Studio Code.
2. Crie `appsettings.Local.json` na raiz da API e preencha `GEMINI_API_KEY` com sua chave. Esse arquivo é ignorado pelo Git e fica fora do pacote de publicação e do contexto do Docker. [Google AI Studio](https://aistudio.google.com/apikey)
3. Execute `dotnet run`. A API inicia em `http://localhost:5280`. O site local em `http://localhost:5215` já aponta para ela.

```json
{
  "GEMINI_API_KEY": ""
}
```

## Endpoints

| Método e rota | Resultado |
| --- | --- |
| `GET /health` | Verifica se a API está rodando e retorna `{"status":"ok"}`. |
| `POST /api/chat` | Recebe uma frase genérica e devolve uma resposta no campo `reply`. |

Exemplo em PowerShell:

```powershell
Invoke-RestMethod http://localhost:5280/health
Invoke-RestMethod http://localhost:5280/api/chat -Method Post -ContentType 'application/json' -Body '{"message":"Estou triste"}'
```

O campo opcional `followUp` é booleano e indica que a resposta deve dar continuidade à conversa. O chat usa respostas guiadas quando a geração falha.

| HTTP | Significado |
| --- | --- |
| `400` | Frase ausente, inválida ou fora da lista aceita. |
| `429` | Limite de chamadas da API ou do Gemini atingido. |
| `502` | Erro do Gemini ou resposta fora do formato esperado. |
| `503` | Chave do Gemini ausente no servidor. |
| `504` | O Gemini excedeu o tempo limite. |

## Enviar para o GitHub

Na pasta da API, confira os arquivos preparados para o commit e envie para o repositório [gathisxj/ola_gabi_api](https://github.com/gathisxj/ola_gabi_api).

```powershell
git status --short
git check-ignore appsettings.Local.json
git commit -m "Publica API Olá, Gabi"
git push -u origin main
```

Se o Git solicitar autenticação, entre na conta proprietária do repositório.

## Publicar gratuitamente no Render

1. No [painel do Render](https://dashboard.render.com/), crie um **Web Service** e conecte `gathisxj/ola_gabi_api`.
2. Selecione a branch `main`, o ambiente **Docker** e o plano **Free**. Deixe o diretório raiz vazio, pois o `Dockerfile` está na raiz do repositório. Em **Health Check Path**, informe `/health`.
3. Em **Environment Variables**, adicione `GEMINI_API_KEY` com a chave do Gemini e `SITE_ORIGIN` com a origem do site, por exemplo `https://gathisxj.github.io`. Use apenas o domínio e o protocolo, sem o caminho `/ola_gabi/`. Se usar um domínio personalizado, informe a origem dele.
4. Após o deploy, copie o endereço do serviço e abra a rota `/health` para confirmar que o servidor está rodando.

O `render.yaml` também permite criar o serviço pelo fluxo **New → Blueprint**, com o plano gratuito e a rota de saúde pré-configurados. No plano Free, o Render suspende o serviço após 15 minutos de inatividade e pode levar cerca de um minuto para reativá-lo. [Web Services](https://render.com/docs/web-services) · [Plano gratuito](https://render.com/docs/free)

## Conectar ao GitHub Pages

No repositório do **site** `ola_gabi`, abra **Settings → Secrets and variables → Actions → Variables**. Crie a variável `CHAT_API_URL` com o endereço HTTPS do serviço seguido de `/api/chat`, como `https://seu-servico.onrender.com/api/chat`. Em seguida, execute novamente **Publicar no GitHub Pages** e teste uma mensagem no site publicado. A variável contém apenas a URL pública. A chave fica em `GEMINI_API_KEY` no Render.
