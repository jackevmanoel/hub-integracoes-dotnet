# Hub de Integrações .NET

Projeto **fictício** de portfólio. Nenhum cliente, pedido ou métrica aqui é real.

API em C# / ASP.NET Core que recebe pedidos de uma loja fictícia, valida, calcula frete e prazo, reserva estoque, simula envio para ERP e transportadora, registra webhooks, retry e idempotência. A demo React espelha as regras com dados fictícios.

## Honestidade sobre experiência
Tenho 6 meses a 1 ano com C#/.NET. Este projeto é estudo aplicado à minha experiência real com e-commerce e integrações em outras stacks, não prova anos de .NET.

## Stack
ASP.NET Core 8 minimal APIs, Entity Framework Core, PostgreSQL, Docker Compose, xUnit, React, TypeScript, Vite, GitHub Actions.

## Rodar
```bash
docker compose up --build
# API http://localhost:5080/swagger
cd frontend && npm install && npm run dev
```

## Endpoints
POST /api/orders, GET /api/orders, GET /api/orders/{id}, POST /api/orders/{id}/retry, POST /api/webhooks/erp, POST /api/webhooks/carrier, GET /api/health, GET /api/integrations/status

## Regras testadas
Pedido sem item recusado, documento inválido recusado, estoque insuficiente recusado, frete/prazo por região e peso, retry com limite, idempotência por chave externa.
