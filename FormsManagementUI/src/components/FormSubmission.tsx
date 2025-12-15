import React, { useState } from 'react';
import { useAppDispatch } from '../store/hooks';
import {
  Box,
  Card,
  CardContent,
  TextField,
  Button,
  Typography,
  Alert,
  Container,
} from '@mui/material';
import { submitForm } from '../services/api';

const FormSubmission: React.FC = () => {
  const [field1, setField1] = useState('');
  const [field2, setField2] = useState('');
  const [field3, setField3] = useState('');
  const [field4, setField4] = useState('');
  const [field5, setField5] = useState('');
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [validationErrors, setValidationErrors] = useState<Record<string, string>>({});

  const validateForm = (): boolean => {
    const errors: Record<string, string> = {};

    if (!field1.trim()) {
      errors.field1 = 'Field 1 is required';
    }
    if (!field2.trim()) {
      errors.field2 = 'Field 2 is required';
    }

    setValidationErrors(errors);
    return Object.keys(errors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    setValidationErrors({});

    if (!validateForm()) {
      return;
    }

    try {
      await submitForm({
        field1: field1.trim(),
        field2: field2.trim(),
        field3: field3.trim() || undefined,
        field4: field4.trim() || undefined,
        field5: field5.trim() || undefined,
      });

      setSuccess('Form submitted successfully!');
      
      // Reset form
      setField1('');
      setField2('');
      setField3('');
      setField4('');
      setField5('');
    } catch (err: any) {
      setError(err.response?.data?.message || 'Failed to submit form');
    }
  };

  return (
    <Container maxWidth="md" sx={{ mt: 4, mb: 4 }}>
      <Card>
        <CardContent sx={{ p: 3 }}>
          <Typography variant="h5" component="h1" gutterBottom>
            Submit Form
          </Typography>

          {error && (
            <Alert severity="error" sx={{ mb: 2 }}>
              {error}
            </Alert>
          )}

          {success && (
            <Alert severity="success" sx={{ mb: 2 }}>
              {success}
            </Alert>
          )}

          <form onSubmit={handleSubmit}>
            <TextField
              fullWidth
              label="Field 1 *"
              value={field1}
              onChange={(e) => setField1(e.target.value)}
              margin="normal"
              required
              error={!!validationErrors.field1}
              helperText={validationErrors.field1}
            />
            <TextField
              fullWidth
              label="Field 2 *"
              value={field2}
              onChange={(e) => setField2(e.target.value)}
              margin="normal"
              required
              error={!!validationErrors.field2}
              helperText={validationErrors.field2}
            />
            <TextField
              fullWidth
              label="Field 3"
              value={field3}
              onChange={(e) => setField3(e.target.value)}
              margin="normal"
            />
            <TextField
              fullWidth
              label="Field 4"
              value={field4}
              onChange={(e) => setField4(e.target.value)}
              margin="normal"
            />
            <TextField
              fullWidth
              label="Field 5"
              value={field5}
              onChange={(e) => setField5(e.target.value)}
              margin="normal"
            />
            <Button
              type="submit"
              fullWidth
              variant="contained"
              size="large"
              sx={{ mt: 3 }}
            >
              Submit
            </Button>
          </form>
        </CardContent>
      </Card>
    </Container>
  );
};

export default FormSubmission;

