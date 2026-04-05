import React from 'react';
import { Navigate, Outlet } from 'react-router-dom';
import { useAuth } from '@/hooks/useAuth';

const RolRoute = ({ allowedRoles = [] }) => {
  const { rol } = useAuth();

  if (!rol || !allowedRoles.includes(rol)) {
    return <Navigate to="/dashboard" replace />;
  }

  return <Outlet />;
};

export default RolRoute;
