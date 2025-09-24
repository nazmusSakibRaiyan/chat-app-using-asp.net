import React from 'react';
import { Card, Row, Col, Button } from 'react-bootstrap';
import { Link } from 'react-router-dom';
import { useAuth } from '../../contexts/AuthContext';
import { getImageUrl } from '../../services/api';

const Dashboard: React.FC = () => {
  const { user } = useAuth();

  return (
    <div>
      <Row className="mb-4">
        <Col>
          <h1>Welcome back, {user?.firstName}!</h1>
          <p className="text-muted">Chat and Collaboration Dashboard</p>
        </Col>
      </Row>

      <Row>
        <Col md={6} lg={4} className="mb-4">
          <Card>
            <Card.Body>
              <Card.Title>Profile</Card.Title>
              <Card.Text>
                View and update your profile information, change password, and manage profile picture.
              </Card.Text>
              <Link to="/profile">
                <Button variant="primary">
                  Manage Profile
                </Button>
              </Link>
            </Card.Body>
          </Card>
        </Col>

        <Col md={6} lg={4} className="mb-4">
          <Card>
            <Card.Body>
              <Card.Title>Chat</Card.Title>
              <Card.Text>
                Join real-time chat rooms and collaborate with other users.
              </Card.Text>
              <Link to="/chat">
                <Button variant="success">
                  Start Chatting
                </Button>
              </Link>
            </Card.Body>
          </Card>
        </Col>

        <Col md={6} lg={4} className="mb-4">
          <Card>
            <Card.Body className="text-center">
              <Card.Title>User Profile</Card.Title>
              
              {/* Profile Picture */}
              <div className="mb-3">
                {user?.profilePictureUrl ? (
                  <img
                    src={getImageUrl(user.profilePictureUrl) || ''}
                    alt="Profile"
                    width="80"
                    height="80"
                    className="rounded-circle mb-2"
                    onError={(e) => {
                      console.error('Failed to load profile image:', user.profilePictureUrl);
                      e.currentTarget.style.display = 'none';
                    }}
                  />
                ) : (
                  <div
                    className="bg-secondary rounded-circle d-flex align-items-center justify-content-center mb-2 mx-auto"
                    style={{ width: '80px', height: '80px' }}
                  >
                    <span className="text-white h4">
                      {user?.firstName?.charAt(0)}{user?.lastName?.charAt(0)}
                    </span>
                  </div>
                )}
              </div>

              <Card.Text>
                <strong>Username:</strong> {user?.username}<br />
                <strong>Email:</strong> {user?.email}<br />
                <strong>Role:</strong> {user?.role}<br />
                <strong>Member since:</strong> {user?.createdAt ? new Date(user.createdAt).toLocaleDateString() : 'N/A'}
              </Card.Text>
            </Card.Body>
          </Card>
        </Col>
      </Row>

      {user?.role === 'Admin' && (
        <Row>
          <Col>
            <Card className="border-warning">
              <Card.Body>
                <Card.Title className="text-warning">Admin Panel</Card.Title>
                <Card.Text>
                  You have administrator privileges. Additional admin features will be available here.
                </Card.Text>
                <Button variant="warning" disabled>
                  Admin Features (Coming Soon)
                </Button>
              </Card.Body>
            </Card>
          </Col>
        </Row>
      )}
    </div>
  );
};

export default Dashboard;