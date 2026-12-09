```mermaid
classDiagram
    direction LR

    class Product {
        +name
        #_price
    }

    class OrderLine {
        +product : Product
        +qty : int
        +cost()
    }

    class Order {
        +customer : Customer
        #_lines : list~OrderLine~
        +add(product, qty)
        +pay(payment : Payment)
    }

    class Customer {
        +name
        +orders : list~Order~
    }

    class Payment {
        <<abstract>>
        +charge(amount)*
    }

    class CardPayment
    class CashPayment

    Customer "1" -- "0..*" Order : places
    Order "1" *-- "0..*" OrderLine : contains
    OrderLine "0..*" --> "1" Product : refers to
    Order ..> Payment : pay() uses
    Payment <|-- CardPayment
    Payment <|-- CashPayment
```