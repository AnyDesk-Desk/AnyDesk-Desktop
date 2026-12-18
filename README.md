# AnyDesk-Desktop

Low-latency remote workstation companion (`v9.7.15`) built around the **DeskRT** video codec—coordinating unattended address-ID routing, inbound session queues, invitation links, and encrypted clipboard/file exchange across enterprise networks.

<p align="center">
<img width="3157" height="1617" alt="images1" src="https://github.com/user-attachments/assets/f97d6d3a-f3ac-45a6-acfb-a94b9c1a1b65" />
![Uploading images2.png…]()


## DeskRT Low-Latency Session Pipeline

- **Managed session queues**: orders inbound support requests and expiring invitation tokens cleanly in [`SessionQueue.cs`]
<p align="center">
<img width="2634" height="2068" alt="images3" src="https://github.com/user-attachments/assets/ff69743f-7810-4c49-9b3a-ee3d71e80890" />

<img width="2222" height="1782" alt="images4" src="https://github.com/user-attachments/assets/b8c53de9-69e6-495c-8fb3-57feb977ee2b" />

## Address ID Routing and Build Target
1. Normalize numeric peer IDs and alias namespaces offline using [`RelayAddress.cs`](files/RelayAddress.cs).
2. Inspect `.NET 8` project properties in [`DeskRtSession.csproj`](files/DeskRtSession.csproj).

<img width="2634" height="2068" alt="images5" src="https://github.com/user-attachments/assets/0df3cbaa-c835-4f71-b63e-6b869c262325" />
