import React, { useState, useEffect, useRef } from 'react';
import { Card, Row, Col, Form, Button, ListGroup, Badge } from 'react-bootstrap';
import { HubConnection, HubConnectionBuilder, LogLevel } from '@microsoft/signalr';
import { useAuth } from '../../contexts/AuthContext';

interface ChatMessage {
  id: string;
  username: string;
  message: string;
  timestamp: string;
  isCurrentUser: boolean;
}

interface OnlineUser {
  connectionId: string;
  username: string;
}

const Chat: React.FC = () => {
  const { user, token } = useAuth();
  const [connection, setConnection] = useState<HubConnection | null>(null);
  const [messages, setMessages] = useState<ChatMessage[]>([]);
  const [onlineUsers, setOnlineUsers] = useState<OnlineUser[]>([]);
  const [messageInput, setMessageInput] = useState('');
  const [connected, setConnected] = useState(false);
  const messagesEndRef = useRef<HTMLDivElement>(null);

  const scrollToBottom = () => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  };

  useEffect(() => {
    scrollToBottom();
  }, [messages]);

  useEffect(() => {
    if (!token || !user) return;

    const newConnection = new HubConnectionBuilder()
      .withUrl(`${process.env.REACT_APP_API_URL || 'http://localhost:5209'}/chatHub`, {
        accessTokenFactory: () => token,
      })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Information)
      .build();

    setConnection(newConnection);

    return () => {
      if (newConnection) {
        newConnection.stop();
      }
    };
  }, [token, user]);

  useEffect(() => {
    if (!connection) return;

    const startConnection = async () => {
      try {
        await connection.start();
        setConnected(true);
        console.log('Connected to chat hub');

        // Set up event listeners
        connection.on('ReceiveMessage', (username: string, message: string, timestamp: string) => {
          const newMessage: ChatMessage = {
            id: Date.now().toString(),
            username,
            message,
            timestamp,
            isCurrentUser: username === user?.username,
          };
          setMessages(prev => [...prev, newMessage]);
        });

        connection.on('UserJoined', (username: string) => {
          const systemMessage: ChatMessage = {
            id: Date.now().toString(),
            username: 'System',
            message: `${username} joined the chat`,
            timestamp: new Date().toISOString(),
            isCurrentUser: false,
          };
          setMessages(prev => [...prev, systemMessage]);
        });

        connection.on('UserLeft', (username: string) => {
          const systemMessage: ChatMessage = {
            id: Date.now().toString(),
            username: 'System',
            message: `${username} left the chat`,
            timestamp: new Date().toISOString(),
            isCurrentUser: false,
          };
          setMessages(prev => [...prev, systemMessage]);
        });

        connection.on('UpdateOnlineUsers', (users: OnlineUser[]) => {
          setOnlineUsers(users);
        });

        connection.on('ReceiveNotification', (message: string) => {
          const notificationMessage: ChatMessage = {
            id: Date.now().toString(),
            username: 'Notification',
            message,
            timestamp: new Date().toISOString(),
            isCurrentUser: false,
          };
          setMessages(prev => [...prev, notificationMessage]);
        });

      } catch (error) {
        console.error('Error connecting to chat hub:', error);
        setConnected(false);
      }
    };

    startConnection();

    return () => {
      connection.off('ReceiveMessage');
      connection.off('UserJoined');
      connection.off('UserLeft');
      connection.off('UpdateOnlineUsers');
      connection.off('ReceiveNotification');
    };
  }, [connection, user?.username]);

  const sendMessage = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!connection || !messageInput.trim()) return;

    try {
      await connection.invoke('SendMessage', messageInput.trim());
      setMessageInput('');
    } catch (error) {
      console.error('Error sending message:', error);
    }
  };

  const formatTimestamp = (timestamp: string) => {
    const date = new Date(timestamp);
    return date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
  };

  const getMessageVariant = (username: string) => {
    if (username === 'System') return 'info';
    if (username === 'Notification') return 'warning';
    return 'light';
  };

  return (
    <div>
      <Row className="mb-4">
        <Col>
          <h1>Chat Room</h1>
          <div className="d-flex align-items-center gap-2">
            <Badge bg={connected ? 'success' : 'danger'}>
              {connected ? 'Connected' : 'Disconnected'}
            </Badge>
            <span className="text-muted">
              {onlineUsers.length} user{onlineUsers.length !== 1 ? 's' : ''} online
            </span>
          </div>
        </Col>
      </Row>

      <Row>
        <Col md={9}>
          <Card style={{ height: '600px' }}>
            <Card.Header>
              <h5 className="mb-0">Messages</h5>
            </Card.Header>
            <Card.Body className="d-flex flex-column">
              <div className="flex-grow-1 overflow-auto mb-3" style={{ maxHeight: '450px' }}>
                {messages.length === 0 ? (
                  <div className="text-center text-muted mt-4">
                    <p>No messages yet. Start the conversation!</p>
                  </div>
                ) : (
                  <div>
                    {messages.map((msg) => (
                      <div
                        key={msg.id}
                        className={`mb-2 ${msg.isCurrentUser ? 'text-end' : 'text-start'}`}
                      >
                        <div
                          className={`d-inline-block p-2 rounded ${
                            msg.isCurrentUser
                              ? 'bg-primary text-white'
                              : `bg-${getMessageVariant(msg.username)}`
                          }`}
                          style={{ maxWidth: '70%' }}
                        >
                          {!msg.isCurrentUser && (
                            <div className="fw-bold small">{msg.username}</div>
                          )}
                          <div>{msg.message}</div>
                          <div className="small opacity-75">
                            {formatTimestamp(msg.timestamp)}
                          </div>
                        </div>
                      </div>
                    ))}
                    <div ref={messagesEndRef} />
                  </div>
                )}
              </div>

              <Form onSubmit={sendMessage}>
                <div className="d-flex gap-2">
                  <Form.Control
                    type="text"
                    placeholder="Type your message..."
                    value={messageInput}
                    onChange={(e) => setMessageInput(e.target.value)}
                    disabled={!connected}
                  />
                  <Button
                    type="submit"
                    variant="primary"
                    disabled={!connected || !messageInput.trim()}
                  >
                    Send
                  </Button>
                </div>
              </Form>
            </Card.Body>
          </Card>
        </Col>

        <Col md={3}>
          <Card>
            <Card.Header>
              <h6 className="mb-0">Online Users ({onlineUsers.length})</h6>
            </Card.Header>
            <Card.Body className="p-0">
              <ListGroup variant="flush">
                {onlineUsers.length === 0 ? (
                  <ListGroup.Item className="text-muted text-center">
                    No users online
                  </ListGroup.Item>
                ) : (
                  onlineUsers.map((onlineUser) => (
                    <ListGroup.Item key={onlineUser.connectionId} className="d-flex align-items-center">
                      <div
                        className="bg-success rounded-circle me-2"
                        style={{ width: '8px', height: '8px' }}
                      />
                      {onlineUser.username}
                      {onlineUser.username === user?.username && (
                        <Badge bg="secondary" className="ms-auto">
                          You
                        </Badge>
                      )}
                    </ListGroup.Item>
                  ))
                )}
              </ListGroup>
            </Card.Body>
          </Card>
        </Col>
      </Row>
    </div>
  );
};

export default Chat;