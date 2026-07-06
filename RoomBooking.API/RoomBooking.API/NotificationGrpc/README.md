# RoomBooking.NotificationGrpc

This folder documents the notification gRPC contract requested for the backend requirement.

The current Web API uses `INotificationGrpcClient` with a mock implementation because the project does not include gRPC NuGet packages. The client logs calls using the configured `NotificationGrpc:Endpoint`, so the booking workflow demonstrates the communication point without changing the database schema or requiring a second project.

To replace the mock with a real gRPC service later:

1. Create a separate ASP.NET Core gRPC project named `RoomBooking.NotificationGrpc`.
2. Reuse `Protos/notification.proto`.
3. Implement `NotificationGrpcService.SendNotification`.
4. Replace `NotificationGrpcClient` with a generated gRPC client implementation.
