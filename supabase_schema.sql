-- Ejecuta este script en el SQL Editor de Supabase
-- Dashboard → SQL Editor → New query

CREATE TABLE IF NOT EXISTS public.usuarios (
  id          UUID          PRIMARY KEY DEFAULT gen_random_uuid(),
  nombre      VARCHAR(100)  NOT NULL,
  email       VARCHAR(255)  NOT NULL UNIQUE,
  password_hash TEXT        NOT NULL,
  created_at  TIMESTAMPTZ   NOT NULL DEFAULT NOW()
);

-- Índice para búsquedas rápidas por email
CREATE INDEX IF NOT EXISTS idx_usuarios_email ON public.usuarios(email);

-- Row Level Security (RLS) - Solo el backend puede acceder con la service_role key
ALTER TABLE public.usuarios ENABLE ROW LEVEL SECURITY;

-- Política: solo el rol de servicio puede leer/escribir (el backend usa anon key con service role)
-- Si usas la anon key, descomenta la siguiente política:
-- CREATE POLICY "allow_all" ON public.usuarios FOR ALL USING (true);
