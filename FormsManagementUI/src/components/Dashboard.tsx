import React from 'react';
import { useAppDispatch, useAppSelector } from '../store/hooks';
import { useNavigate } from 'react-router-dom';
import {
  Box,
  Container,
  Typography,
  Button,
  AppBar,
  Toolbar,
} from '@mui/material';
import { logout } from '../store/slices/authSlice';
import FormSubmission from './FormSubmission';

const Dashboard: React.FC = () => {
  const { user } = useAppSelector((state) => state.auth);
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  const handleLogout = () => {
    dispatch(logout());
    navigate('/login');
  };

  return (
    <>
      <AppBar position="static">
        <Toolbar>
          <Typography variant="h6" component="div" sx={{ flexGrow: 1 }}>
            Forms Management System
          </Typography>
          <Typography variant="body2" sx={{ mr: 2 }}>
            {user?.fullName} ({user?.email})
          </Typography>
          {user?.role === 'Admin' && (
            <Button color="inherit" onClick={() => navigate('/admin')} sx={{ mr: 1 }}>
              Admin Panel
            </Button>
          )}
          <Button color="inherit" onClick={handleLogout}>
            Logout
          </Button>
        </Toolbar>
      </AppBar>
      <FormSubmission />
    </>
  );
};

export default Dashboard;

