import { useState } from 'react';
import { Toaster } from 'react-hot-toast';
import { authService } from '../services/auth.service';
import StatsCards from '../components/dashboard/StatsCards';
import AiChat from '../components/dashboard/AiChat';
import ExcelUpload from '../components/dashboard/ExcelUpload';
import Header from '../components/common/Header';
import Sidebar from '../components/common/Sidebar';

const AdminDashboard = () => {
  const [activeTab, setActiveTab] = useState('dashboard');
  const user = authService.getCurrentUser();

  const tabs = [
    { id: 'dashboard', name: 'Dashboard', icon: '📊' },
    { id: 'employees', name: 'Empleados', icon: '👥' },
    { id: 'ai', name: 'Asistente IA', icon: '🤖' },
    { id: 'excel', name: 'Importar Excel', icon: '📄' },
    { id: 'reports', name: 'Reportes', icon: '📈' },
  ];

  const renderContent = () => {
    switch (activeTab) {
      case 'dashboard':
        return (
          <div className="space-y-6">
            <div>
              <h2 className="text-2xl font-bold text-gray-900 mb-2">
                Bienvenido, {user?.nombreCompleto || 'Administrador'}
              </h2>
              <p className="text-gray-600">
                Panel de control de TalentoPlus SAS
              </p>
            </div>
            
            <StatsCards />
            
            <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
              <div className="lg:col-span-1">
                <AiChat />
              </div>
              <div className="lg:col-span-1">
                <div className="bg-white rounded-lg shadow p-6">
                  <h3 className="text-lg font-semibold text-gray-900 mb-4">
                    Acciones Rápidas
                  </h3>
                  <div className="space-y-3">
                    <button className="w-full text-left px-4 py-3 bg-blue-50 hover:bg-blue-100 rounded-lg transition-colors">
                      <span className="font-medium text-blue-700">➕ Crear Nuevo Empleado</span>
                      <p className="text-sm text-blue-600">Agregar empleado manualmente</p>
                    </button>
                    <button className="w-full text-left px-4 py-3 bg-green-50 hover:bg-green-100 rounded-lg transition-colors">
                      <span className="font-medium text-green-700">📊 Generar Reporte Mensual</span>
                      <p className="text-sm text-green-600">Exportar datos del mes actual</p>
                    </button>
                    <button className="w-full text-left px-4 py-3 bg-purple-50 hover:bg-purple-100 rounded-lg transition-colors">
                      <span className="font-medium text-purple-700">📧 Enviar Comunicado</span>
                      <p className="text-sm text-purple-600">Notificar a todos los empleados</p>
                    </button>
                  </div>
                </div>
              </div>
            </div>
          </div>
        );
      
      case 'ai':
        return (
          <div className="space-y-6">
            <div>
              <h2 className="text-2xl font-bold text-gray-900 mb-2">
                Asistente de Inteligencia Artificial
              </h2>
              <p className="text-gray-600">
                Consulta información en lenguaje natural
              </p>
            </div>
            <AiChat />
          </div>
        );
      
      case 'excel':
        return (
          <div className="space-y-6">
            <div>
              <h2 className="text-2xl font-bold text-gray-900 mb-2">
                Importación desde Excel
              </h2>
              <p className="text-gray-600">
                Sube archivos Excel para registrar empleados masivamente
              </p>
            </div>
            <ExcelUpload />
          </div>
        );
      
      default:
        return (
          <div className="text-center py-12">
            <h3 className="text-xl font-semibold text-gray-900">
              {tabs.find(t => t.id === activeTab)?.name}
            </h3>
            <p className="text-gray-600 mt-2">Contenido en desarrollo</p>
          </div>
        );
    }
  };

  return (
    <div className="min-h-screen bg-gray-100">
      <Toaster position="top-right" />
      <Header />
      
      <div className="flex">
        <Sidebar activeTab={activeTab} onTabChange={setActiveTab} tabs={tabs} />
        
        <main className="flex-1 p-6">
          {renderContent()}
        </main>
      </div>
    </div>
  );
};

export default AdminDashboard;