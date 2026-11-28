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

