import { useState } from 'react';
import { employeesService } from '../../services/employees.service';
import { PaperAirplaneIcon } from '@heroicons/react/24/outline';
import { toast } from 'react-hot-toast';

const AiChat = () => {
  const [query, setQuery] = useState('');
  const [response, setResponse] = useState('');
  const [loading, setLoading] = useState(false);
  const [history, setHistory] = useState([]);

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!query.trim()) return;

    setLoading(true);
    const userQuery = query;
    setQuery('');

    try {
      const result = await employeesService.askAI(userQuery);
      const aiResponse = result.data.answer || result.data;
      
      setHistory([...history, {
        query: userQuery,
        response: aiResponse,
        timestamp: new Date().toLocaleTimeString()
      }]);
      
      setResponse(aiResponse);
      toast.success('Consulta procesada');
    } catch (error) {
      toast.error('Error procesando consulta');
      console.error(error);
    } finally {
      setLoading(false);
    }
  };

  const exampleQueries = [
    "¿Cuántos auxiliares hay?",
    "¿Cuántos empleados en Tecnología?",
    "¿Cuántos están inactivos?",
    "Total de empleados"
  ];

  return (
    <div className="bg-white rounded-lg shadow">
      <div className="p-6 border-b">
        <h3 className="text-lg font-semibold text-gray-900">
          Asistente de IA para RRHH
        </h3>
        <p className="text-sm text-gray-600">
          Haz preguntas en lenguaje natural sobre los datos del sistema
        </p>
      </div>

      <div className="p-6">
        {/* Historial */}
        {history.length > 0 && (
          <div className="mb-6 space-y-4 max-h-60 overflow-y-auto">
            {history.map((item, index) => (
              <div key={index} className="space-y-2">
                <div className="flex justify-end">
                  <div className="bg-primary-100 text-primary-800 rounded-lg p-3 max-w-xs">
                    <p className="font-medium">Tú:</p>
                    <p>{item.query}</p>
                  </div>
                </div>
                <div className="flex justify-start">
                  <div className="bg-gray-100 text-gray-800 rounded-lg p-3 max-w-xs">
                    <p className="font-medium">IA:</p>
                    <p>{item.response}</p>
                    <p className="text-xs text-gray-500 mt-1">{item.timestamp}</p>
                  </div>
                </div>
              </div>
            ))}
          </div>
        )}

        {/* Consulta actual */}
        {response && !loading && (
          <div className="mb-6 p-4 bg-blue-50 rounded-lg">
            <h4 className="font-medium text-blue-800 mb-2">Respuesta:</h4>
            <p className="text-blue-700">{response}</p>
          </div>
        )}

        {/* Ejemplos */}
        <div className="mb-6">
          <p className="text-sm font-medium text-gray-700 mb-2">Ejemplos:</p>
          <div className="flex flex-wrap gap-2">
            {exampleQueries.map((example, index) => (
              <button
                key={index}
                onClick={() => setQuery(example)}
                className="px-3 py-1 text-sm bg-gray-100 hover:bg-gray-200 rounded-full transition-colors"
              >
                {example}
              </button>
            ))}
          </div>
        </div>

        {/* Formulario */}
        <form onSubmit={handleSubmit}>
          <div className="flex gap-2">
            <input
              type="text"
              value={query}
              onChange={(e) => setQuery(e.target.value)}
              placeholder="Escribe tu pregunta..."
              className="flex-1 px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 focus:border-transparent"
              disabled={loading}
            />
            <button
              type="submit"
              disabled={loading || !query.trim()}
              className="px-4 py-2 bg-primary-600 text-white rounded-lg hover:bg-primary-700 focus:outline-none focus:ring-2 focus:ring-primary-500 focus:ring-offset-2 disabled:opacity-50 disabled:cursor-not-allowed"
            >
              {loading ? (
                <span className="flex items-center">
                  <svg className="animate-spin h-5 w-5 mr-2" viewBox="0 0 24 24">
                    <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" fill="none"/>
                    <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"/>
                  </svg>
                  Procesando...
                </span>
              ) : (
                <span className="flex items-center">
                  <PaperAirplaneIcon className="h-5 w-5 mr-2" />
                  Enviar
                </span>
              )}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default AiChat;