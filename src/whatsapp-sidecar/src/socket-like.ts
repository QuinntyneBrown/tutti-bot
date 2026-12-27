/** The part of a Baileys socket the transport uses. */
export interface SocketLike {
  ev: { on(event: string, listener: (payload: any) => void): unknown };
  sendMessage(jid: string, content: { text: string }, options: { messageId: string }): Promise<unknown>;
  logout(): Promise<unknown>;
  end(error: Error | undefined): unknown;
}
