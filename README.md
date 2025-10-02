# EcommerceMicroservices

Este projeto implementa uma arquitetura de microsserviços para uma plataforma de e-commerce, focando na gestão de estoque e vendas. A solução é construída com .NET 8, orquestrada via Docker Compose e utiliza o Ocelot API Gateway para roteamento e agregação de requisições.

## Visão Geral da Arquitetura

A arquitetura é baseada em microsserviços, onde cada serviço é responsável por uma funcionalidade específica, promovendo modularidade, escalabilidade e resiliência. A comunicação entre os serviços é gerenciada por um API Gateway e uma fila de mensagens.

### Componentes Principais

- **ApiGateway (Ocelot)**: Atua como o ponto de entrada para todas as requisições externas, roteando-as para os microsserviços apropriados. Também pode lidar com autenticação, autorização e agregação de respostas.
- **Identity.API**: Responsável pela gestão de usuários, autenticação (via JWT) e autorização.
- **Inventory.API**: Gerencia o catálogo de produtos e o controle de estoque.
- **Sales.API**: Lida com a criação e gestão de pedidos de vendas.

### Tecnologias Utilizadas

- **Backend**: .NET 8 (C#)
- **Orquestração de Contêineres**: Docker e Docker Compose
- **API Gateway**: Ocelot
- **Banco de Dados**: SQL Server (via contêiner Docker)
- **Fila de Mensagens**: RabbitMQ (via contêiner Docker)
- **Ferramentas de Sincronização**: `wait-for-it.sh` para garantir a ordem de inicialização dos serviços.

## Pré-requisitos

Para executar este projeto, você precisará ter instalado:

- **[Docker Desktop](https://www.docker.com/products/docker-desktop )**: Inclui o Docker Engine e o Docker Compose (recomenda-se a versão V2).
- **[.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0 )**: Necessário para construir e executar as aplicações .NET, embora o Docker se encarregue da maioria das dependências.
- **Git**: Para clonar o repositório.

## Como Rodar o Projeto Localmente

Siga estas etapas para configurar e iniciar todos os microsserviços:

1.  **Clone o Repositório**:

    Abra seu terminal ou prompt de comando e execute:
    ```bash
    git clone <URL_DO_SEU_REPOSITORIO>
    cd EcommerceMicroservices
    ```

2.  **Construa e Inicie os Contêineres Docker**:

    Certifique-se de estar no diretório raiz do projeto (`EcommerceMicroservices`), onde o arquivo `docker-compose.yml` está localizado. Em seguida, execute o comando:
    ```bash
    docker-compose up -d --build --force-recreate
    ```
    Este comando realizará as seguintes ações:
    -   **`docker-compose up -d`**: Inicia todos os serviços definidos no `docker-compose.yml` em segundo plano (detached mode).
    -   **`--build`**: Força a reconstrução das imagens Docker para cada serviço, garantindo que quaisquer alterações nos Dockerfiles ou no código-fonte sejam incorporadas.
    -   **`--force-recreate`**: Recria todos os contêineres, mesmo que não haja alterações na configuração, o que é útil para garantir um estado limpo e aplicar novas configurações de `entrypoint.sh`.

3.  **Verifique o Status dos Contêineres**:

    Após a execução do comando anterior, verifique se todos os serviços foram iniciados corretamente:
    ```bash
    docker-compose ps
    ```
    Todos os serviços listados devem exibir o status `Up`.

4.  **Acesse o API Gateway e Teste os Endpoints**:

    O API Gateway estará acessível em `http://localhost:5000`.

    Você pode explorar os endpoints e testar as funcionalidades através do Swagger UI do API Gateway, disponível em `http://localhost:5000/swagger`.

    **Exemplos de Endpoints (via API Gateway )**:
    -   **Inventory.API**: `http://localhost:5000/inventory/products` (GET para listar produtos )
    -   **Sales.API**: `http://localhost:5000/sales/orders` (GET para listar pedidos )
    -   **Identity.API**: `http://localhost:5000/identity/auth/login` (POST para autenticação )

## Depuração e Solução de Problemas Comuns

Se você encontrar problemas durante a inicialização ou execução dos serviços, siga estas dicas:

-   **Verificar Logs dos Contêineres**: A primeira etapa para diagnosticar problemas é verificar os logs de cada serviço. Substitua `<nome_do_servico>` pelo nome do serviço que está falhando (ex: `inventory-service`, `sales-service`, `api-gateway`).
    ```bash
    docker-compose logs <nome_do_servico>
    ```

-   **Problemas com `wait-for-it.sh`**: Se os serviços `inventory-service` ou `sales-service` estiverem saindo com erros como `exec: --: invalid option`, isso geralmente indica um problema na forma como o comando é passado para o `wait-for-it.sh` ou na sua execução. Verifique os arquivos `entrypoint.sh` desses serviços para garantir que o comando principal (`exec "$DOTNET_PATH" <Service>.API.dll`) esteja correto e seja executado após a espera pelo SQL Server.

-   **Conectividade entre Serviços**: Se os serviços não conseguem se comunicar, verifique:
    -   **Nomes de Serviço no `docker-compose.yml`**: Certifique-se de que os nomes de host usados nos `appsettings.json` e `ocelot.json` correspondem aos nomes dos serviços definidos no `docker-compose.yml` (ex: `sql-server`, `rabbitmq`).
    -   **Rede Docker**: O Docker Compose cria uma rede interna para os serviços. Verifique se não há conflitos de porta ou problemas de rede.

-   **Reiniciar o Docker Daemon**: Em alguns casos, reiniciar o serviço Docker pode resolver problemas de comunicação ou estado corrompido.
    ```bash
    sudo systemctl restart docker
    ```

-   **Limpeza Completa do Ambiente Docker**: Se os problemas persistirem, uma limpeza completa pode ser necessária para remover imagens antigas, volumes e contêineres que possam estar causando conflitos.
    ```bash
    docker-compose down -v --rmi all --remove-orphans
    ```
    Após a limpeza, tente reconstruir e iniciar os serviços novamente (`docker-compose up -d --build --force-recreate`).

## Parar e Remover os Contêineres

Para parar e remover todos os contêineres, volumes e redes criados pelo Docker Compose, execute o seguinte comando no diretório raiz do projeto:

```bash
docker-compose down -v --rmi all --remove-orphans