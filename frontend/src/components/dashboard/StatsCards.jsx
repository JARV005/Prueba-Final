import { useEffect, useState } from 'react';
import { employeesService } from '../../services/employees.service';
import { 
  UsersIcon, 
  CheckCircleIcon, 
  VacationIcon, 
  BuildingOfficeIcon 
} from '@heroicons/react/24/outline';

const StatsCards = () => {
  const [stats, setStats] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadStats();
  }, []);

  const loadStats = async () => {
    try {
      const response = await employeesService.getDashboardStats();
      setStats(response.data);
    } catch (error) {
      console.error('Error cargando estadísticas:', error);
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
      {[...Array(4)].map((_, i) => (
        <div key={i} className="bg-white rounded-lg shadow p-6 animate-pulse">
          <div className="h-4 bg-gray-200 rounded w-1/2 mb-4"></div>
          <div className="h-8 bg-gray-200 rounded w-3/4"></div>
        </div>
      ))}
    </div>;
  }

  const cards = [
    {
      title: 'Total Empleados',
      value: stats?.totalEmpleados || 0,
      icon: UsersIcon,
      color: 'bg-blue-500',
      textColor: 'text-blue-500'
    },
    {
      title: 'Empleados Activos',
      value: stats?.empleadosActivos || 0,
      icon: CheckCircleIcon,
      color: 'bg-green-500',
      textColor: 'text-green-500'
    },
    {
      title: 'Empleados Vacaciones',
      value: stats?.empleadosVacaciones || 0,
      icon: VacationIcon,
      color: 'bg-yellow-500',
      textColor: 'text-yellow-500'
    },
    {
      title: 'Departamento Top',
      value: stats?.departamentoTop || 'N/A',
      subtitle: `${stats?.empleadosPorDepartamento || 0} empleados`,
      icon: BuildingOfficeIcon,
      color: 'bg-purple-500',
      textColor: 'text-purple-500'
    }
  ];

  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
      {cards.map((card, index) => (
        <div key={index} className="bg-white rounded-lg shadow p-6">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm font-medium text-gray-600">{card.title}</p>
              <p className="text-2xl font-semibold mt-2">{card.value}</p>
              {card.subtitle && (
                <p className="text-sm text-gray-500 mt-1">{card.subtitle}</p>
              )}
            </div>
            <div className={`${card.color} p-3 rounded-full`}>
              <card.icon className="h-6 w-6 text-white" />
            </div>
          </div>
        </div>
      ))}
    </div>
  );
};

export default StatsCards;