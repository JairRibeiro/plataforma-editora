'use client';

import { useEffect, useState, useRef } from 'react';
import { useRouter } from 'next/navigation';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/Card';
import { Button } from '@/components/ui/Button';
import { LoadingSpinner } from '@/components/ui/LoadingSpinner';
import { Toast, useToast } from '@/components/ui/Toast';
import { ErrorMessage } from '@/components/ui/ErrorMessage';
import { api } from '@/lib/api';
import { formatCurrency, formatDate, formatCNPJ, STATUS_COLORS } from '@/lib/utils';
import { EscolaDto, EscolaComMensalidadesDto } from '@/types';

export default function AdminPage() {
  const router = useRouter();
  const { toasts, showToast, removeToast } = useToast();
  const [escolas, setEscolas] = useState<EscolaDto[]>([]);
  const [escolaSelecionada, setEscolaSelecionada] = useState<EscolaComMensalidadesDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [loadingMensalidades, setLoadingMensalidades] = useState(false);
  const [loadingSair, setLoadingSair] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const hasLoadedRef = useRef(false);

  useEffect(() => {
    if (!hasLoadedRef.current) {
      hasLoadedRef.current = true;
      carregarEscolas();
    }
  }, []);

  const carregarEscolas = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await api.getEscolas();
      setEscolas(data);
    } catch (error) {
      const errorMessage = error instanceof Error ? error.message : 'Erro ao carregar escolas';
      setError(errorMessage);
      showToast(errorMessage, 'error');
      console.error(error);
    } finally {
      setLoading(false);
    }
  };

  const carregarMensalidades = async (escolaId: number) => {
    try {
      setLoadingMensalidades(true);
      const data = await api.getMensalidadesPorEscola(escolaId);
      setEscolaSelecionada(data);
    } catch (error) {
      showToast('Erro ao carregar mensalidades da escola', 'error');
      console.error(error);
    } finally {
      setLoadingMensalidades(false);
    }
  };

  const handleSair = () => {
    setLoadingSair(true);
    router.push('/');
  };

  return (
    <div className="min-h-screen bg-gray-50 p-4 md:p-8">
      {/* Toasts */}
      {toasts.map((toast) => (
        <Toast
          key={toast.id}
          message={toast.message}
          type={toast.type}
          onClose={() => removeToast(toast.id)}
        />
      ))}

      {/* Header */}
      <div className="max-w-7xl mx-auto mb-6">
        <div className="flex justify-between items-center">
          <div>
            <h1 className="text-3xl font-bold text-gray-800">Painel do Administrador</h1>
            <p className="text-gray-600 mt-1">Gerenciamento de escolas e mensalidades</p>
          </div>
          <Button onClick={handleSair} variant="secondary" disabled={loadingSair}>
            {loadingSair ? (
              <div className="flex items-center justify-center gap-2">
                <div className="animate-spin rounded-full h-4 w-4 border-b-2 border-gray-600"></div>
                <span>Saindo...</span>
              </div>
            ) : (
              'Sair'
            )}
          </Button>
        </div>
      </div>

      <div className="max-w-7xl mx-auto grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Lista de Escolas */}
        <Card>
          <CardHeader>
            <CardTitle>Escolas Cadastradas</CardTitle>
          </CardHeader>
          <CardContent>
            {loading ? (
              <LoadingSpinner />
            ) : error ? (
              <ErrorMessage
                title="Erro ao Conectar"
                message={error}
                onRetry={carregarEscolas}
              />
            ) : escolas.length === 0 ? (
              <p className="text-gray-500 text-center py-8">Nenhuma escola cadastrada</p>
            ) : (
              <div className="space-y-3">
                {escolas.map((escola) => (
                  <div
                    key={escola.id}
                    className={`p-4 border rounded-lg cursor-pointer transition-all ${
                      escolaSelecionada?.id === escola.id
                        ? 'border-blue-600 bg-blue-50'
                        : 'border-gray-200 hover:border-blue-300'
                    }`}
                    onClick={() => carregarMensalidades(escola.id)}
                  >
                    <h3 className="font-semibold text-gray-800">{escola.nome}</h3>
                    <p className="text-sm text-gray-600">CNPJ: {formatCNPJ(escola.cnpj)}</p>
                    <p className="text-sm text-gray-600">{escola.endereco}</p>
                  </div>
                ))}
              </div>
            )}
          </CardContent>
        </Card>

        {/* Mensalidades da Escola Selecionada */}
        <Card>
          <CardHeader>
            <CardTitle>
              {escolaSelecionada ? `Mensalidades - ${escolaSelecionada.nome}` : 'Selecione uma escola'}
            </CardTitle>
          </CardHeader>
          <CardContent>
            {loadingMensalidades ? (
              <LoadingSpinner />
            ) : escolaSelecionada ? (
              <div className="space-y-4">
                {/* Resumo Financeiro */}
                <div className="grid grid-cols-2 gap-4">
                  <div className="bg-green-50 p-4 rounded-lg">
                    <p className="text-sm text-gray-600">Total Pago</p>
                    <p className="text-2xl font-bold text-green-700">
                      {formatCurrency(escolaSelecionada.totalPago)}
                    </p>
                    <p className="text-xs text-gray-500">
                      {escolaSelecionada.quantidadeParcelasPagas} parcelas
                    </p>
                  </div>
                  <div className="bg-yellow-50 p-4 rounded-lg">
                    <p className="text-sm text-gray-600">Total Pendente</p>
                    <p className="text-2xl font-bold text-yellow-700">
                      {formatCurrency(escolaSelecionada.totalPendente)}
                    </p>
                    <p className="text-xs text-gray-500">
                      {escolaSelecionada.quantidadeParcelasPendentes} parcelas
                    </p>
                  </div>
                </div>

                <div className="bg-blue-50 p-4 rounded-lg">
                  <p className="text-sm text-gray-600">Total Geral</p>
                  <p className="text-3xl font-bold text-blue-700">
                    {formatCurrency(escolaSelecionada.totalGeral)}
                  </p>
                </div>

                {/* Lista de Parcelas */}
                <div className="mt-6">
                  <h4 className="font-semibold text-gray-800 mb-3">Parcelas dos Alunos</h4>
                  <div className="space-y-2 max-h-96 overflow-y-auto">
                    {escolaSelecionada.parcelas.map((parcela) => (
                      <div
                        key={parcela.id}
                        className="p-3 border border-gray-200 rounded-lg hover:bg-gray-50"
                      >
                        <div className="flex justify-between items-start mb-2">
                          <div>
                            <p className="font-medium text-gray-800">{parcela.nomeAluno}</p>
                            <p className="text-sm text-gray-600">
                              Parcela {parcela.numeroParcela} - Venc: {formatDate(parcela.dataVencimento)}
                            </p>
                          </div>
                          <span
                            className={`px-2 py-1 rounded text-xs font-semibold ${
                              STATUS_COLORS[parcela.status]
                            }`}
                          >
                            {parcela.status}
                          </span>
                        </div>
                        <div className="flex justify-between items-center">
                          <p className="font-semibold text-gray-800">
                            {formatCurrency(parcela.valor)}
                          </p>
                          {parcela.dataPagamento && (
                            <p className="text-xs text-gray-500">
                              Pago em {formatDate(parcela.dataPagamento)}
                            </p>
                          )}
                        </div>
                      </div>
                    ))}
                  </div>
                </div>
              </div>
            ) : (
              <p className="text-gray-500 text-center py-8">
                Selecione uma escola para visualizar as mensalidades
              </p>
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
