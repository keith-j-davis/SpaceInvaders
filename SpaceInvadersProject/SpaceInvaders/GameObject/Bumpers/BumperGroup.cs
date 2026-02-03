using System;
using System.Diagnostics;

namespace SE456
{
    public class BumperGroup : Composite
    {
        public BumperGroup(GameObject.Name name, SpriteGame.Name spriteName, float posX, float posY)
            : base(name, spriteName)
        {
            BumperFactory pFbumper = new BumperFactory(SpriteBatch.Name.Wall, SpriteBatch.Name.Wall);
            
            this.Add(pFbumper.Create(GameObject.Name.BumperRight, BumperCategory.Type.Right, posX + 622f, posY));
            this.Add(pFbumper.Create(GameObject.Name.BumperLeft, BumperCategory.Type.Left, posX, posY));

            this.x = posX;
            this.y = posY;

            this.poColObj.pColSprite.SetColor(1, 1, 1);

            this.name = name;
        }

        ~BumperGroup()
        {

        }

        public override void Accept(ColVisitor other)
        {
            // Important: at this point we have an Alien
            // Call the appropriate collision reaction            
            other.Visit(this);
        }
        public override void Update()
        {
            base.BaseUpdateBoundingBox(this);
            base.Update();
        }

        public override void Visit(Ship a)
        {
            // BirdGroup vs WallGroup
            // Debug.WriteLine("collide: {0} with {1}", a, this);

            // BirdGroup vs WallGroup
            //              go down a level in Wall Group.
            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(this);
            ColPair.Collide(a, pGameObj);
        }

        public override void Visit(ShipRoot m)
        {
            // MissileRoot vs WallRoot
            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(m);

            ColPair.Collide(pGameObj, this);
        }

        // Data: ---------------


    }
}