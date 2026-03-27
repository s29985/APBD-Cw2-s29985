namespace APBD_Cw2_s29985.Models;

public class Camera : Equipment
{
    public int Megapixels { get; set; }
    public bool IsDSLR { get; set; }

    public Camera(string name, int megapixels, bool isDSLR) : base(name)
    {
        Megapixels = megapixels;
        IsDSLR = isDSLR;
    }
}
