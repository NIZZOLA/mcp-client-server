# Exemplo de Implementação MCP Client/Server com Inteligência Artificial

Este repositório apresenta uma solução de exemplo para implementação de um sistema cliente-servidor utilizando o protocolo MCP (Message Communication Protocol), integrando recursos de inteligência artificial.

## Visão Geral

O repositório possui dois projetos que demonstram como criar e consumir serviços MCP em .NET (compatível com .NET 8 e .NET 9), incluindo:

- **Servidor MCP**: Responsável por receber, processar e responder mensagens dos clientes. O servidor utiliza técnicas de IA para processar comandos, analisar dados ou tomar decisões automatizadas.
- **Cliente MCP**: Envia mensagens e comandos ao servidor, recebendo respostas processadas com auxílio de IA.

## Funcionalidades

- Comunicação assíncrona entre cliente e servidor via MCP.
- Processamento de mensagens utilizando algoritmos de IA (exemplo: classificação, análise de texto, automação de decisões).
- Estrutura modular e extensível para integração de novos recursos de IA.

## Estrutura do Projeto

- `McpWeatherServer/`: Implementação do servidor MCP com integração de IA.

### Bibliotecas Utilizadas

Este projeto utiliza as seguintes bibliotecas NuGet:

- **Microsoft.AspNetCore.Http**: Fornece tipos para manipulação de requisições e respostas HTTP.
- **Microsoft.Extensions.Http**: Suporte para integração e configuração de clientes HTTP.
- **ModelContextProtocol**: Protocolo para modelagem de contexto, útil para comunicação e integração de modelos.
- **ModelContextProtocol.AspNetCore**: Integração do ModelContextProtocol com aplicações ASP.NET Core.
- **Microsoft.Extensions.Hosting**: Suporte para aplicações hospedadas e gerenciamento de ciclo de vida.
- **System.Net.Http.Json**: Extensões para serialização e desserialização JSON em requisições HTTP.

- `MCPClient/`: Implementação do cliente MCP para envio e recebimento de mensagens.

# MCPClient - Bibliotecas Utilizadas

Este projeto utiliza as seguintes bibliotecas NuGet:

- **Azure.AI.OpenAI**: Cliente para acessar serviços OpenAI via Azure.
- **Azure.Identity**: Fornece métodos de autenticação para serviços Azure.
- **Microsoft.Extensions.AI**: Extensões para integração de IA em aplicações .NET.
- **Microsoft.Extensions.AI.OpenAI**: Integração de IA OpenAI com extensões Microsoft.
- **ModelContextProtocol**: Protocolo para contexto de modelo (versão pré-lançamento).
- **ModelContextProtocol.AspNetCore**: Integração do protocolo de contexto de modelo com ASP.NET Core (versão pré-lançamento).
 
- `README.md`: Este arquivo de documentação.

## Como Executar

1. Compile as soluções com o .NET 8 ou .NET 9.
2. Inicie o projeto do servidor.
3. Execute o projeto do cliente para enviar comandos e receber respostas.

## Exemplos de Uso

- O cliente envia uma mensagem solicitando análise de texto.
- O servidor processa a mensagem utilizando IA e retorna o resultado ao cliente.

## Observações

- Este projeto é um exemplo educacional e pode ser expandido para aplicações reais.
- A integração de IA pode ser adaptada conforme a necessidade, utilizando bibliotecas como ML.NET ou serviços externos.

## Licença

Este projeto é fornecido apenas para fins de demonstração e aprendizado.
