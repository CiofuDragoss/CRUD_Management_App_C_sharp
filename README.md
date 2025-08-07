# CRUD Management App in C#


**Technologies:** Windows Forms, C#, relational database, **classic & clean OOP design and implementation**. Best practices were used across db and app design (hashed passwords, no deletion of rent records, etc.), simulating
a real-world solution as much as possible.

### Overview
This application is designed for a fictional construction equipment company and includes all essential features:

- Inventory management  
- Handling the rental process for each type of equipment  
- **CRUD** operations (Create, Read, Update, Delete) on the main entities  

> **Note:** Exports for receipts or other documents are not implemented  but can be added later.

---

## Administrator Features
<img width="1211" height="1019" alt="pic1" src="https://github.com/user-attachments/assets/f223ab92-2d73-4372-b8fd-9c91234c93cd" />

1. **Inventory Management**  
   - Create, view, update and delete equipment records  
   - Define details: name, qty, hourly rate

2. **Equipment Images**  
   - Associate images with equipment
  



3. **Rental Process**
   - Initiate rental contracts  
   - Assign equipment to a client for a specified period  
   - Track contract status (active, completed, canceled)  
5. **Account management**
   <img width="904" height="425" alt="pic3" src="https://github.com/user-attachments/assets/93dd5c17-1119-40f4-ae4b-297d60449b19" />

   - Manage accounts using the provided root codes. (create, edit, delete)
---

## Database Design
<img width="1093" height="780" alt="baza date" src="https://github.com/user-attachments/assets/8af5deb7-39b3-432e-946f-012c1b6ec343" />

A normalized relational model was chosen.
Best db practices were applied.


With this design, the application remains robust, maintainable, and easy to extend, while enforcing clear integrity rules and ensuring good performance for typical transactional operations.

