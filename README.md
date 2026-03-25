
# Checkpoint 4 - API de Brinquedos (FIAP)

# 🧸 BrinquedosAPI

API desenvolvida em ASP.NET Core para gerenciamento de brinquedos, contendo operações completas de CRUD.

---

## 🚀 Tecnologias utilizadas

* C#
* ASP.NET Core
* Entity Framework Core
* SQL Server
* Swagger

---

## 📦 Funcionalidades

A API permite:

* ✅ Listar todos os brinquedos
* ✅ Buscar brinquedo por ID
* ✅ Cadastrar novo brinquedo
* ✅ Atualizar brinquedo existente
* ✅ Deletar brinquedo

---

## 🛠️ Como executar o projeto

1. Clonar o repositório ou extrair o arquivo .zip

2. Acessar a pasta do projeto:

```
cd FIAP_API_Brinquedos_cp
cd BrinquedosAPI
```

3. Executar o projeto:

```
dotnet run
```

4. Acessar o Swagger:

```
http://localhost:5000/swagger
```

---

## 🗄️ Banco de Dados

O projeto utiliza SQL Server com Entity Framework.

Para criar o banco, execute:

```
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## 📌 Exemplo de JSON

```
{
  "nome": "Carrinho Hot Wheels",
  "tipo": "Veículo",
  "classificacao": "Livre",
  "tamanho": "Pequeno",
  "preco": 29.90
}
```

---

## 📷 Testes

Os testes foram realizados via Swagger, garantindo o funcionamento completo das rotas.

---

## 👨‍💻 Autor

Projeto desenvolvido para fins acadêmicos (FIAP).
Rafael terra Teodoro       RM560955
Enzo Elia Terraga          RM560901
Otoniel Arantes Barbado    RM560112
