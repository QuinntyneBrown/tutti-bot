# 08 · Connect to Tutti

## Your first connection
You want your bot to send its first job to Tutti.
Start by connecting this host to a Tutti client.

## Make a client
Before sending jobs, give Tutti Bot its own client.
In Tutti, open Clients & network, then Clients.
Choose New client, name it Tutti Bot, then Create token.
Tutti shows this client token once.
Keep the real token out of recordings and notes.

## Connect in setup
In Tutti Bot setup, find the Tutti address field.
Enter Tutti’s address, such as https://localhost:7443.
Plain HTTP is accepted only for Tutti on this computer.
For HTTPS, this computer must trust Tutti’s certificate.
Paste the token into Client token.
Select Connect and wait for Tutti to answer.
The screen says Connected. Tutti knows this client as Test client.
That name is synthetic in this demonstration.
Select Continue to move to the next setup step.

## Check before saving
The Connect button posts the address and token to the local host.
The host asks Tutti for GET /api/client through IEngineClient.
It sends the token as a bearer credential for that check.
This verifies the client; it does not create a job.
The host checks HTTPS certificates with the operating system.
There is no switch to skip certificate validation.

## Keep the accepted connection
The accepted token goes to the OS credential store.
The address and Tutti’s client name go into local settings.
GET settings returns address, client name, and store label.
The token is not returned in the settings response.
The engine gate opens and reports the connection as healthy.
The sender wakes for queued work; data consent still gates sends.

## Fix a rejected token
A wrong token gets a 401 from Tutti.
Setup marks Client token and shows the 401 reason.
It says Tutti rejected this token, then asks for a new one.
Because the check failed, the new token was not stored.
Enter the corrected token and select Connect again.
After setup, go to Settings and select Replace token.
A blank field uses the stored token only at its checked address.

## Recover from a stopped engine
If Tutti is stopped, the host says Tutti didn’t answer.
Nothing is changed, so the address and token can be retried.
Start Tutti, then select Connect again.
If the certificate is untrusted, fix trust as Tutti describes.
Do not turn off certificate checks to force the connection.

## Check what connected means
Look for the Connected message and the client name from Tutti.
The token-store label tells you where the host keeps the secret.
First setup waits for your data consent before sending jobs.
The host uses the client API to create jobs.
The host keeps schedules itself.
This token cannot create workflows or schedules.