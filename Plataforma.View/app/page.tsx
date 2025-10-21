'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/Card';
import { Button } from '@/components/ui/Button';
import { Autocomplete } from '@/components/ui/Autocomplete';
import { LoadingSpinner } from '@/components/ui/LoadingSpinner';
import { api } from '@/lib/api';
import { UserProfile } from '@/types';

export default function HomePage() {
  const router = useRouter();
  const [selectedProfile, setSelectedProfile] = useState<UserProfile | null>(null);
  const [selectedAluno, setSelectedAluno] = useState<{ id: number; nome: string } | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  const handleLogin = () => {
    if (!selectedProfile) return;

    setIsLoading(true);

    if (selectedProfile === 'administrador') {
      router.push('/admin');
    } else {
      // Para o responsável, precisamos do ID do aluno
      if (selectedAluno) {
        router.push(`/responsavel?alunoId=${selectedAluno.id}`);
      }
    }
  };

  const handleSearchAlunos = async (termo: string) => {
    try {
      const results = await api.buscarAlunos(termo);
      return results;
    } catch (error) {
      console.error('Erro ao buscar alunos:', error);
      return [];
    }
  };

  const handleLoadInitialAlunos = async () => {
    try {
      const results = await api.listarAlunos();
      return results;
    } catch (error) {
      console.error('Erro ao carregar lista inicial de alunos:', error);
      return [];
    }
  };

  return (
    <div className="min-h-screen bg-gradient-to-br from-blue-50 to-indigo-100 flex items-center justify-center p-4">
      <Card className="w-full max-w-md">
        <CardHeader>
          <CardTitle className="text-center">
            Plataforma da Editora
          </CardTitle>
          <p className="text-center text-gray-600 mt-2">
            Selecione seu perfil para acessar o sistema
          </p>
        </CardHeader>
        <CardContent>
          <div className="space-y-4">
            {/* Seleção de Perfil */}
            <div className="space-y-3">
              <button
                onClick={() => setSelectedProfile('administrador')}
                className={`w-full p-4 rounded-lg border-2 transition-all duration-200 cursor-pointer hover:shadow-md active:scale-[0.98] ${
                  selectedProfile === 'administrador'
                    ? 'border-blue-600 bg-blue-50 shadow-sm'
                    : 'border-gray-200 hover:border-blue-300 hover:bg-blue-50/30'
                }`}
              >
                <div className="flex items-center gap-3">
                  <div className="w-12 h-12 rounded-full bg-blue-600 flex items-center justify-center text-white text-xl font-bold shadow-md">
                    A
                  </div>
                  <div className="text-left">
                    <h3 className="font-semibold text-gray-800">Administrador</h3>
                    <p className="text-sm text-gray-600">
                      Gerenciar escolas e mensalidades
                    </p>
                  </div>
                </div>
              </button>

              <button
                onClick={() => setSelectedProfile('responsavel')}
                className={`w-full p-4 rounded-lg border-2 transition-all duration-200 cursor-pointer hover:shadow-md active:scale-[0.98] ${
                  selectedProfile === 'responsavel'
                    ? 'border-green-600 bg-green-50 shadow-sm'
                    : 'border-gray-200 hover:border-green-300 hover:bg-green-50/30'
                }`}
              >
                <div className="flex items-center gap-3">
                  <div className="w-12 h-12 rounded-full bg-green-600 flex items-center justify-center text-white text-xl font-bold shadow-md">
                    R
                  </div>
                  <div className="text-left">
                    <h3 className="font-semibold text-gray-800">Responsável Financeiro</h3>
                    <p className="text-sm text-gray-600">
                      Visualizar e pagar parcelas
                    </p>
                  </div>
                </div>
              </button>
            </div>

            {/* Autocomplete de Aluno (apenas para Responsável) */}
            {selectedProfile === 'responsavel' && (
              <div className="mt-4">
                <Autocomplete
                  label="Buscar Aluno"
                  placeholder="Digite o nome do aluno..."
                  onSearch={handleSearchAlunos}
                  onLoadInitial={handleLoadInitialAlunos}
                  onSelect={(aluno) => setSelectedAluno(aluno)}
                  minChars={2}
                />
                {selectedAluno && (
                  <div className="mt-2 p-3 bg-green-50 border border-green-200 rounded-lg">
                    <p className="text-sm font-medium text-green-900">
                      Aluno selecionado: {selectedAluno.nome}
                    </p>
                  </div>
                )}
              </div>
            )}

            {/* Botão de Acessar */}
            <Button
              onClick={handleLogin}
              disabled={!selectedProfile || (selectedProfile === 'responsavel' && !selectedAluno) || isLoading}
              variant="primary"
              className="w-full mt-6"
              size="lg"
            >
              {isLoading ? (
                <div className="flex items-center justify-center gap-2">
                  <div className="animate-spin rounded-full h-5 w-5 border-b-2 border-white"></div>
                  <span>Acessando...</span>
                </div>
              ) : (
                'Acessar Sistema'
              )}
            </Button>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
