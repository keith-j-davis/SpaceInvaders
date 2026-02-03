using System;
using System.Diagnostics;

namespace SE456
{
    public class Key
    {
        public Key(Azul.AZUL_KEY _key, Command _pCommand)
        {
            this.key = _key;
            this.poCommand = _pCommand;
            this.pressed = false;
            this.released = false;
            this.triggered = false;
        }

        public void Update()
        {
            if (Azul.Keyboard.KeyPressed(this.key))
            {
                this.pressed = true;
            }
            else
            {
                if (this.pressed)
                {
                    this.released = true;
                }
            }

            if (this.pressed && !this.triggered)
            {
                this.poCommand.Execute(0f);
                this.triggered = true;
            }

            if (this.released)
            {
                this.pressed = false;
                this.released = false;
                this.triggered = false;
            }
        }

        private Azul.AZUL_KEY key;
        private Command poCommand;
        private bool pressed;
        private bool released;
        private bool triggered;
    }
}
