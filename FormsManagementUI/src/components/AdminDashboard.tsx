import React from 'react';
import { useAppDispatch, useAppSelector } from '../store/hooks';
import { useNavigate } from 'react-router-dom';
import {
  AppBar,
  Toolbar,
  Typography,
  Button,
} from '@mui/material';
import { logout } from '../store/slices/authSlice';
import AdminSubmissions from './AdminSubmissions';

const AdminDashboard: React.FC = () => {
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
            Admin Panel - Forms Management System
          </Typography>
          <Typography variant="body2" sx={{ mr: 2 }}>
            {user?.fullName} ({user?.email})
          </Typography>
          <Button color="inherit" onClick={() => navigate('/dashboard')} sx={{ mr: 1 }}>
            User Dashboard
          </Button>
          <Button color="inherit" onClick={handleLogout}>
            Logout
          </Button>
        </Toolbar>
      </AppBar>
      <AdminSubmissions />
    </>
  );
};

export default AdminDashboard;

