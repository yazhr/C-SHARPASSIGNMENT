# Day 12 Hospital Billing Class Diagram

```mermaid
classDiagram
    class IPayable {
        <<interface>>
        +PayBill()
    }

    class IDisposable {
        <<interface>>
        +Dispose()
    }

    class Visit {
        <<abstract>>
        +string VisitId
        +CalculateBill() double
        +DisplayBill()
        +CreateVisit(type, id) Visit
        +BillingType() string
    }

    class OutpatientVisit {
        -consultationFee double
        +CalculateBill() double
        +BillingType() string
    }

    class InpatientVisit {
        -days int
        -roomCharge double
        +CalculateBill() double
    }

    class EmergencyVisit {
        -treatmentFee double
        -emergencyCharge double
        +CalculateBill() double
    }

    class Patient {
        +string Name
    }

    class Doctor {
        +string Name
    }

    class HospitalRecord {
        -Patient patient
        -Doctor doctor
        -Visit visit
        +CalculateBill() double
        +CalculateBill(discount) double
    }

    Visit <|-- OutpatientVisit
    Visit <|-- InpatientVisit
    Visit <|-- EmergencyVisit
    Visit ..|> IPayable
    Visit ..|> IDisposable
    HospitalRecord *-- Patient
    HospitalRecord *-- Doctor
    HospitalRecord *-- Visit
```
