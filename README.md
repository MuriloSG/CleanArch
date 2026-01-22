# CleanArch

Uma aplicação .NET 8 construída seguindo os princípios da Clean Architecture, implementando padrões modernos de desenvolvimento como CQRS, Unit of Work e utilizando tecnologias como MediatR, Entity Framework e Dapper.

## Arquitetura

O projeto segue a Clean Architecture com separação clara de responsabilidades em camadas bem definidas:

- **CleanArch.Domain**: Entidades de negócio e abstrações
- **CleanArch.Application**: Casos de uso, comandos, queries e handlers
- **CleanArch.Infrastructure**: Implementações de persistência e infraestrutura
- **CleanArch.Api**: Camada de apresentação (Controllers e APIs)
- **CleanArch.CrossCutting**: Configurações e injeção de dependência

## Principais Conceitos Utilizados

### CQRS (Command Query Responsibility Segregation)

O CQRS separa as operações de leitura (Query) das operações de escrita (Command), permitindo otimizar cada uma de forma independente. No projeto, comandos são utilizados para modificar dados, enquanto queries são responsáveis apenas por consultas, proporcionando maior flexibilidade e performance.

### MediatR

O MediatR é um padrão mediator que desacopla a comunicação entre objetos. Ele atua como um intermediário entre os controllers e os handlers, simplificando o código e promovendo o princípio da responsabilidade única. Cada comando ou query possui seu respectivo handler que contém a lógica de negócio específica.

### Notification Pattern (MediatR)

O padrão de notificação permite que múltiplos handlers respondam a um único evento de forma assíncrona. Isso é útil para implementar side effects, como envio de emails, logs ou atualizações em cache, sem acoplar essas responsabilidades ao fluxo principal da aplicação.

### Entity Framework (EF)

O Entity Framework Core é o ORM principal utilizado para operações de escrita (Commands). Ele fornece um mapeamento objeto-relacional robusto, migrações automáticas e change tracking, facilitando o gerenciamento de dados complexos e relacionamentos entre entidades.

### Dapper

O Dapper é um micro ORM utilizado para operações de leitura (Queries) que precisam de alta performance. Por ser mais leve que o EF e trabalhar diretamente com SQL, oferece maior controle sobre as consultas e melhor performance em cenários de leitura intensiva.

### Unit of Work

O padrão Unit of Work coordena o trabalho de múltiplos repositórios, garantindo que todas as operações sejam executadas como uma única transação. Isso mantém a consistência dos dados e permite rollback automático em caso de falhas, além de centralizar o controle de transações.

## Benefícios da Arquitetura

- **Separação de Responsabilidades**: Cada camada tem uma função específica e bem definida
- **Testabilidade**: Facilita a criação de testes unitários e de integração
- **Manutenibilidade**: Código organizado e fácil de modificar e estender
- **Performance**: Otimização independente para operações de leitura e escrita
- **Escalabilidade**: Estrutura preparada para crescimento e mudanças de requisitos

## Tecnologias

- .NET 8
- ASP.NET Core
- Entity Framework Core
- Dapper
- MediatR
- SQL Server (configurável)