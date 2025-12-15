import React, { useState } from 'react'; // <-- AGREGAR React
import { useNavigate } from 'react-router-dom';
import { authService } from '../../services/auth.service';
import { toast } from 'react-hot-toast';

const DashboardPage = () => {
  const [activeTab, setActiveTab] = useState('overview');
  const navigate = useNavigate();
  const user = authService.getCurrentUser();

  const handleLogout = () => {
    authService.logout();
    toast.success('Sesión cerrada exitosamente');
    navigate('/login');
  };

  const tabs = [
    { id: 'overview', name: 'Resumen', icon: '📊' },
    { id: 'employees', name: 'Empleados', icon: '👥' },
    { id: 'ai', name: 'Asistente IA', icon: '🤖' },
    { id: 'excel', name: 'Importar Excel', icon: '📄' },
    { id: 'reports', name: 'Reportes', icon: '📈' },
  ];

  return (
    <div className="min-h-screen bg-gray-100">
      {/* Header */}
      <header className="bg-white shadow">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex justify-between items-center py-4">
            <div className="flex items-center">
              <h1 className="text-2xl font-bold text-gray-900">
                🚀 TalentoPlus SAS
              </h1>
              <span className="ml-4 px-3 py-1 bg-blue-100 text-blue-800 text-sm font-medium rounded-full">
                {user?.rol || 'Empleado'}
              </span>
            </div>
            <div className="flex items-center space-x-4">
              <span className="text-gray-700">
                {user?.nombreCompleto || 'Usuario'}
              </span>
              <button
                onClick={handleLogout}
                className="px-4 py-2 text-sm font-medium text-gray-700 hover:text-gray-900"
              >
                Cerrar Sesión
              </button>
            </div>
          </div>
        </div>
      </header>

      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {/* Pestañas */}
        <div className="mb-8">
          <div className="border-b border-gray-200">
            <nav className="-mb-px flex space-x-8">
              {tabs.map((tab) => (
                <button
                  key={tab.id}
                  onClick={() => setActiveTab(tab.id)}
                  className={`
                    whitespace-nowrap py-4 px-1 border-b-2 font-medium text-sm
                    ${activeTab === tab.id
                      ? 'border-blue-500 text-blue-600'
                      : 'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300'
                    }
                  `}
                >
                  <span className="mr-2">{tab.icon}</span>
                  {tab.name}
                </button>
              ))}
            </nav>
          </div>
        </div>

        {/* Contenido */}
        <div className="bg-white rounded-lg shadow p-6">
          <h2 className="text-2xl font-bold text-gray-900 mb-6">
            Bienvenido al Sistema de Gestión de Empleados
          </h2>

          {activeTab === 'overview' && (
            <div className="space-y-6">
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
                {/* Tarjetas de estadísticas */}
                <div className="bg-blue-50 p-6 rounded-lg border border-blue-100">
                  <div className="flex items-center justify-between">
                    <div>
                      <p className="text-sm font-medium text-blue-600">Total Empleados</p>
                      <p className="text-3xl font-bold text-blue-900 mt-2">0</p>
                    </div>
                    <span className="text-2xl">👥</span>
                  </div>
                </div>

                <div className="bg-green-50 p-6 rounded-lg border border-green-100">
                  <div className="flex items-center justify-between">
                    <div>
                      <p className="text-sm font-medium text-green-600">Activos</p>
                      <p className="text-3xl font-bold text-green-900 mt-2">0</p>
                    </div>
                    <span className="text-2xl">✅</span>
                  </div>
                </div>

                <div className="bg-yellow-50 p-6 rounded-lg border border-yellow-100">
                  <div className="flex items-center justify-between">
                    <div>
                      <p className="text-sm font-medium text-yellow-600">En Vacaciones</p>
                      <p className="text-3xl font-bold text-yellow-900 mt-2">0</p>
                    </div>
                    <span className="text-2xl">🏖️</span>
                  </div>
                </div>

                <div className="bg-purple-50 p-6 rounded-lg border border-purple-100">
                  <div className="flex items-center justify-between">
                    <div>
                      <p className="text-sm font-medium text-purple-600">Departamento Top</p>
                      <p className="text-3xl font-bold text-purple-900 mt-2">N/A</p>
                    </div>
                    <span className="text-2xl">🏢</span>
                  </div>
                </div>
              </div>

              {/* Acciones rápidas */}
              <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                <div className="bg-gray-50 p-6 rounded-lg">
                  <h3 className="text-lg font-semibold text-gray-900 mb-4">
                    Acciones Rápidas
                  </h3>
                  <div className="space-y-3">
                    <button className="w-full text-left p-4 bg-white border border-gray-200 rounded-lg hover:bg-gray-50 transition-colors">
                      <span className="font-medium text-gray-900">📥 Importar desde Excel</span>
                      <p className="text-sm text-gray-600 mt-1">Carga masiva de empleados</p>
                    </button>
                    <button className="w-full text-left p-4 bg-white border border-gray-200 rounded-lg hover:bg-gray-50 transition-colors">
                      <span className="font-medium text-gray-900">📊 Generar Reporte</span>
                      <p className="text-sm text-gray-600 mt-1">Exportar datos del sistema</p>
                    </button>
                    <button className="w-full text-left p-4 bg-white border border-gray-200 rounded-lg hover:bg-gray-50 transition-colors">
                      <span className="font-medium text-gray-900">🤖 Consultar IA</span>
                      <p className="text-sm text-gray-600 mt-1">Preguntar sobre datos</p>
                    </button>
                  </div>
                </div>

                <div className="bg-gray-50 p-6 rounded-lg">
                  <h3 className="text-lg font-semibold text-gray-900 mb-4">
                    Información del Sistema
                  </h3>
                  <div className="space-y-4">
                    <div className="flex justify-between items-center">
                      <span className="text-gray-600">API Backend</span>
                      <span className="font-medium">✅ Conectado</span>
                    </div>
                    <div className="flex justify-between items-center">
                      <span className="text-gray-600">Base de Datos</span>
                      <span className="font-medium">✅ PostgreSQL</span>
                    </div>
                    <div className="flex justify-between items-center">
                      <span className="text-gray-600">Autenticación</span>
                      <span className="font-medium">✅ JWT</span>
                    </div>
                    <div className="flex justify-between items-center">
                      <span className="text-gray-600">Versión</span>
                      <span className="font-medium">1.0.0</span>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          )}

          {activeTab === 'ai' && (
            <div className="space-y-6">
              <h3 className="text-xl font-semibold text-gray-900">
                Asistente de Inteligencia Artificial
              </h3>
              <div className="bg-blue-50 border border-blue-200 rounded-lg p-6">
                <p className="text-blue-800">
                  Esta funcionalidad permite hacer preguntas en lenguaje natural sobre los datos del sistema.
                  <br />
                  <span className="font-medium">Ejemplos:</span> "¿Cuántos auxiliares hay?", "¿Cuántos empleados en tecnología?"
                </p>
              </div>
              <div className="text-center py-12">
                <span className="text-6xl mb-4">🤖</span>
                <p className="text-gray-600">Funcionalidad en desarrollo</p>
              </div>
            </div>
          )}

          {activeTab === 'excel' && (
            <div className="space-y-6">
              <h3 className="text-xl font-semibold text-gray-900">
                Importación desde Excel
              </h3>
              <div className="border-2 border-dashed border-gray-300 rounded-lg p-12 text-center">
                <span className="text-4xl mb-4">📄</span>
                <p className="text-gray-600 mb-4">
                  Arrastra y suelta tu archivo Excel aquí, o haz clic para seleccionar
                </p>
                <button className="px-6 py-3 bg-blue-600 text-white rounded-lg hover:bg-blue-700">
                  Seleccionar Archivo
                </button>
                <p className="text-sm text-gray-500 mt-4">
                  Formatos soportados: .xlsx, .xls
                </p>
              </div>
            </div>
          )}

          {activeTab !== 'overview' && activeTab !== 'ai' && activeTab !== 'excel' && (
            <div className="text-center py-12">
              <span className="text-4xl mb-4">🚧</span>
              <h3 className="text-xl font-semibold text-gray-900 mb-2">
                En Desarrollo
              </h3>
              <p className="text-gray-600">
                Esta sección está actualmente en desarrollo.
              </p>
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default DashboardPage;